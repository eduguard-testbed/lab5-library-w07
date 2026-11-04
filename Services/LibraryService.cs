using Library.Exceptions;
using Library.Models;
using Library.Storage;

namespace Library.Services;

/// <summary>Реалізація сервісу керування бібліотекою, видачами та статистикою.</summary>
public class LibraryService : ILibraryService
{
    /// <summary>Максимальна кількість книг у читача одночасно.</summary>
    public const int MaxActiveLoansPerReader = 3;

    /// <summary>Стандартний термін видачі у днях.</summary>
    public const int LoanDurationDays = 14;

    /// <summary>Штраф за один день прострочення в гривнях.</summary>
    public const decimal DailyFineUah = 5m;

    private static readonly string[] UkrainianMonths =
    {
        "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
        "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень"
    };

    private readonly IRepository _repository;
    private readonly LibraryData _data;

    /// <summary>Ініціалізує сервіс бібліотеки та завантажує дані зі сховища.</summary>
    public LibraryService(IRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _data = _repository.Load();
    }

    /// <inheritdoc />
    public void AddBook(Book book)
    {
        ValidateBook(book);
        string isbn = NormalizeIsbn(book.Isbn);
        if (FindBook(isbn) is not null)
            throw new DuplicateEntityException($"Книга з ISBN '{isbn}' вже існує у фонді.");

        _data.Books.Add(new Book
        {
            Isbn = isbn,
            Title = book.Title.Trim(),
            Author = book.Author.Trim(),
            Year = book.Year,
            Genre = book.Genre.Trim(),
            Copies = book.Copies
        });
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public void UpdateBook(Book book)
    {
        ValidateBook(book);
        string isbn = NormalizeIsbn(book.Isbn);
        Book existing = FindBook(isbn) ?? throw new BookNotFoundException(isbn);
        int activeLoans = CountActiveLoansForBook(isbn);

        if (book.Copies < activeLoans)
            throw new BusinessRuleException($"Не можна встановити {book.Copies} прим., бо зараз видано {activeLoans} прим.");

        existing.Title = book.Title.Trim();
        existing.Author = book.Author.Trim();
        existing.Year = book.Year;
        existing.Genre = book.Genre.Trim();
        existing.Copies = book.Copies;
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public void RemoveBook(string isbn)
    {
        string normalized = NormalizeIsbn(isbn);
        Book existing = FindBook(normalized) ?? throw new BookNotFoundException(normalized);
        if (CountActiveLoansForBook(normalized) > 0)
            throw new BusinessRuleException($"Не можна видалити книгу '{existing.Title}', поки вона видана читачам.");

        _data.Books.Remove(existing);
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public void AddReader(Reader reader)
    {
        ValidateReader(reader);
        if (FindReader(reader.CardNumber) is not null)
            throw new DuplicateEntityException($"Читач із квитком #{reader.CardNumber} вже зареєстрований.");

        _data.Readers.Add(new Reader
        {
            CardNumber = reader.CardNumber,
            FullName = reader.FullName.Trim(),
            Phone = reader.Phone.Trim(),
            RegisteredAt = reader.RegisteredAt == default ? DateTime.Now : reader.RegisteredAt
        });
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public void UpdateReader(Reader reader)
    {
        ValidateReader(reader);
        Reader existing = FindReader(reader.CardNumber) ?? throw new ReaderNotFoundException(reader.CardNumber);
        existing.FullName = reader.FullName.Trim();
        existing.Phone = reader.Phone.Trim();
        if (reader.RegisteredAt != default)
            existing.RegisteredAt = reader.RegisteredAt;
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public void RemoveReader(int cardNumber)
    {
        Reader existing = FindReader(cardNumber) ?? throw new ReaderNotFoundException(cardNumber);
        if (CountActiveLoansForReader(cardNumber) > 0)
            throw new BusinessRuleException($"Не можна видалити читача {existing.FullName}, бо він має неповернені книги.");

        _data.Readers.Remove(existing);
        _repository.Save(_data);
    }

    /// <inheritdoc />
    public Loan IssueBook(string isbn, int cardNumber, DateTime now)
    {
        string normalized = NormalizeIsbn(isbn);
        Book book = FindBook(normalized) ?? throw new BookNotFoundException(normalized);
        Reader reader = FindReader(cardNumber) ?? throw new ReaderNotFoundException(cardNumber);

        if (CountActiveLoansForReader(reader.CardNumber) >= MaxActiveLoansPerReader)
            throw new BusinessRuleException($"Читач {reader.FullName} вже має максимум книг ({MaxActiveLoansPerReader}).");

        if (book.Copies - CountActiveLoansForBook(book.Isbn) <= 0)
            throw new BusinessRuleException($"Усі примірники книги \"{book.Title}\" зараз видані.");

        int nextId = _data.Loans.Count == 0 ? 1 : _data.Loans.Max(l => l.Id) + 1;
        var loan = new Loan
        {
            Id = nextId,
            Isbn = book.Isbn,
            CardNumber = reader.CardNumber,
            IssuedAt = now,
            DueAt = now.AddDays(LoanDurationDays)
        };
        _data.Loans.Add(loan);
        _repository.Save(_data);
        return loan;
    }

    /// <inheritdoc />
    public decimal ReturnBook(int loanId, DateTime now)
    {
        Loan loan = _data.Loans.FirstOrDefault(l => l.Id == loanId) ?? throw new LoanNotFoundException(loanId);
        if (loan.IsReturned)
            throw new BusinessRuleException($"Видача #{loanId} вже закрита {loan.ReturnedAt:yyyy-MM-dd}.");
        if (now < loan.IssuedAt)
            throw new LibraryValidationException("Дата повернення не може бути ранішою за дату видачі.");

        loan.ReturnedAt = now;
        decimal fine = CalculateFine(loan.DueAt, now);
        _repository.Save(_data);
        return fine;
    }

    /// <inheritdoc />
    public IReadOnlyList<Book> SearchBooks(string? text, int? year, string? genre, string sortBy)
    {
        IEnumerable<Book> query = _data.Books;

        if (!string.IsNullOrWhiteSpace(text))
        {
            string s = text.Trim();
            query = query.Where(b => b.Title.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                                     b.Author.Contains(s, StringComparison.OrdinalIgnoreCase));
        }
        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value);
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre.Contains(genre.Trim(), StringComparison.OrdinalIgnoreCase));

        return ParseSortField(sortBy) switch
        {
            BookSortField.Author => query.OrderBy(b => b.Author, StringComparer.OrdinalIgnoreCase).ThenBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToList(),
            BookSortField.Year => query.OrderBy(b => b.Year).ThenBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToList(),
            _ => query.OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToList()
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<Book> GetAllBooks() => _data.Books.OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToList();

    /// <inheritdoc />
    public Book? GetBookByIsbn(string isbn) => string.IsNullOrWhiteSpace(isbn) ? null : FindBook(NormalizeIsbn(isbn));

    /// <inheritdoc />
    public int GetAvailableCopies(string isbn)
    {
        string normalized = NormalizeIsbn(isbn);
        Book book = FindBook(normalized) ?? throw new BookNotFoundException(normalized);
        return Math.Max(0, book.Copies - CountActiveLoansForBook(normalized));
    }

    /// <inheritdoc />
    public IReadOnlyList<Reader> GetAllReaders() => _data.Readers.OrderBy(r => r.CardNumber).ToList();

    /// <inheritdoc />
    public Reader? GetReaderByCard(int cardNumber) => FindReader(cardNumber);

    /// <inheritdoc />
    public IReadOnlyList<Loan> GetActiveLoans() => _data.Loans.Where(l => !l.IsReturned).OrderBy(l => l.DueAt).ToList();

    /// <inheritdoc />
    public IReadOnlyList<Loan> GetAllLoans() => _data.Loans.OrderByDescending(l => l.IssuedAt).ThenByDescending(l => l.Id).ToList();

    /// <inheritdoc />
    public IReadOnlyList<PopularBookStat> GetTopPopularBooks(int count = 5)
    {
        if (count <= 0) return Array.Empty<PopularBookStat>();
        return _data.Loans
            .GroupBy(l => l.Isbn, StringComparer.OrdinalIgnoreCase)
            .Select(g => new { Book = FindBook(g.Key), Count = g.Count() })
            .Where(x => x.Book is not null)
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Book!.Title, StringComparer.OrdinalIgnoreCase)
            .Take(count)
            .Select(x => new PopularBookStat(x.Book!, x.Count))
            .ToList();
    }

    /// <inheritdoc />
    public IReadOnlyList<OverdueReaderStat> GetOverdueReaders(DateTime now)
    {
        return _data.Loans
            .Where(l => l.IsOverdue(now))
            .GroupBy(l => l.CardNumber)
            .Select(g => new { Reader = FindReader(g.Key), Count = g.Count(), Fine = g.Sum(l => CalculateFine(l.DueAt, now)) })
            .Where(x => x.Reader is not null)
            .OrderByDescending(x => x.Fine)
            .ThenBy(x => x.Reader!.FullName, StringComparer.OrdinalIgnoreCase)
            .Select(x => new OverdueReaderStat(x.Reader!, x.Count, x.Fine))
            .ToList();
    }

    /// <inheritdoc />
    public double GetAverageLoanDurationDays()
    {
        List<Loan> returned = _data.Loans.Where(l => l.ReturnedAt.HasValue).ToList();
        return returned.Count == 0 ? 0.0 : returned.Average(l => (l.ReturnedAt!.Value - l.IssuedAt).TotalDays);
    }

    /// <inheritdoc />
    public IReadOnlyList<MonthlyLoanStat> GetMonthlyLoanCounts(int year)
    {
        Dictionary<int, int> counts = _data.Loans
            .Where(l => l.IssuedAt.Year == year)
            .GroupBy(l => l.IssuedAt.Month)
            .ToDictionary(g => g.Key, g => g.Count());

        return Enumerable.Range(1, 12)
            .Select(m => new MonthlyLoanStat(m, UkrainianMonths[m - 1], counts.GetValueOrDefault(m)))
            .ToList();
    }

    /// <inheritdoc />
    public void SeedSampleData(DateTime now)
    {
        if (_data.Books.Count > 0 || _data.Readers.Count > 0 || _data.Loans.Count > 0)
            throw new BusinessRuleException("Тестові дані можна додати лише до порожньої бібліотеки.");

        _data.Books.AddRange(new[]
        {
            new Book { Isbn = "978-0-00-000101-1", Title = "Тіні старого лісу", Author = "Марко Вигаданий", Year = 2018, Genre = "Фентезі", Copies = 3 },
            new Book { Isbn = "978-0-00-000102-8", Title = "Алгоритми без паніки", Author = "Олена Прикладова", Year = 2021, Genre = "Навчальна", Copies = 2 },
            new Book { Isbn = "978-0-00-000103-5", Title = "Станція на орбіті", Author = "Тарас Космічний", Year = 2020, Genre = "Фантастика", Copies = 4 },
            new Book { Isbn = "978-0-00-000104-2", Title = "Загадка сьомого ключа", Author = "Ірина Детективна", Year = 2019, Genre = "Детектив", Copies = 2 },
            new Book { Isbn = "978-0-00-000105-9", Title = "Історія вигаданого міста", Author = "Богдан Літописець", Year = 2015, Genre = "Історія", Copies = 1 },
            new Book { Isbn = "978-0-00-000106-6", Title = "Архітектура коду", Author = "Олена Прикладова", Year = 2023, Genre = "Навчальна", Copies = 3 }
        });
        _data.Readers.AddRange(new[]
        {
            new Reader { CardNumber = 1001, FullName = "Петренко Андрій Тестовий", Phone = "+380000001001", RegisteredAt = now.AddMonths(-6) },
            new Reader { CardNumber = 1002, FullName = "Коваленко Марія Умовна", Phone = "+380000001002", RegisteredAt = now.AddMonths(-4) },
            new Reader { CardNumber = 1003, FullName = "Сидоренко Олег Прикладовий", Phone = "+380000001003", RegisteredAt = now.AddMonths(-2) }
        });
        _data.Loans.AddRange(new[]
        {
            new Loan { Id = 1, Isbn = "978-0-00-000101-1", CardNumber = 1001, IssuedAt = now.AddDays(-25), DueAt = now.AddDays(-11), ReturnedAt = now.AddDays(-13) },
            new Loan { Id = 2, Isbn = "978-0-00-000102-8", CardNumber = 1001, IssuedAt = now.AddDays(-20), DueAt = now.AddDays(-6) },
            new Loan { Id = 3, Isbn = "978-0-00-000103-5", CardNumber = 1002, IssuedAt = now.AddDays(-10), DueAt = now.AddDays(4) },
            new Loan { Id = 4, Isbn = "978-0-00-000101-1", CardNumber = 1003, IssuedAt = now.AddDays(-18), DueAt = now.AddDays(-4), ReturnedAt = now.AddDays(-5) },
            new Loan { Id = 5, Isbn = "978-0-00-000106-6", CardNumber = 1002, IssuedAt = now.AddDays(-5), DueAt = now.AddDays(9) }
        });
        _repository.Save(_data);
    }

    private Book? FindBook(string isbn) => _data.Books.FirstOrDefault(b => string.Equals(b.Isbn, isbn, StringComparison.OrdinalIgnoreCase));
    private Reader? FindReader(int cardNumber) => _data.Readers.FirstOrDefault(r => r.CardNumber == cardNumber);
    private int CountActiveLoansForBook(string isbn) => _data.Loans.Count(l => !l.IsReturned && string.Equals(l.Isbn, isbn, StringComparison.OrdinalIgnoreCase));
    private int CountActiveLoansForReader(int card) => _data.Loans.Count(l => !l.IsReturned && l.CardNumber == card);

    private static decimal CalculateFine(DateTime dueAt, DateTime now)
    {
        int overdueDays = (now.Date - dueAt.Date).Days;
        return overdueDays > 0 ? overdueDays * DailyFineUah : 0m;
    }

    private static string NormalizeIsbn(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new LibraryValidationException("ISBN не може бути порожнім.");
        return isbn.Trim().ToUpperInvariant();
    }

    private static BookSortField ParseSortField(string? sortBy) => sortBy?.Trim().ToLowerInvariant() switch
    {
        "author" or "автор" or "2" => BookSortField.Author,
        "year" or "рік" or "3" => BookSortField.Year,
        _ => BookSortField.Title
    };

    private static void ValidateBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        string isbn = NormalizeIsbn(book.Isbn);
        if (isbn.Length < 10 || isbn.Length > 20 || !isbn.All(c => char.IsDigit(c) || c is '-' or 'X'))
            throw new LibraryValidationException("Некоректний формат ISBN (10–20 символів: цифри, дефіси або X).");
        if (string.IsNullOrWhiteSpace(book.Title)) throw new LibraryValidationException("Назва книги не може бути порожньою.");
        if (string.IsNullOrWhiteSpace(book.Author)) throw new LibraryValidationException("Автор книги не може бути порожнім.");
        int maxYear = DateTime.Now.Year + 1;
        if (book.Year < 1450 || book.Year > maxYear)
            throw new LibraryValidationException($"Рік видання має бути в межах від 1450 до {maxYear}.");
        if (string.IsNullOrWhiteSpace(book.Genre)) throw new LibraryValidationException("Жанр книги не може бути порожнім.");
        if (book.Copies < 0) throw new LibraryValidationException("Кількість примірників не може бути від'ємною.");
    }

    private static void ValidateReader(Reader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (reader.CardNumber <= 0) throw new LibraryValidationException("Номер квитка має бути додатним числом.");
        if (string.IsNullOrWhiteSpace(reader.FullName) || reader.FullName.Trim().Length < 2)
            throw new LibraryValidationException("ПІБ читача має містити щонайменше 2 символи.");
        if (string.IsNullOrWhiteSpace(reader.Phone)) throw new LibraryValidationException("Номер телефону не може бути порожнім.");
        string phone = reader.Phone.Trim();
        int digits = phone.Count(char.IsDigit);
        if (!phone.All(c => char.IsDigit(c) || c is '+' or '-' or ' ' or '(' or ')') || digits < 7 || digits > 15)
            throw new LibraryValidationException("Некоректний формат номера телефону.");
    }
}
