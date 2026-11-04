using Library.Exceptions;
using Library.Models;
using Library.Services;

namespace Library.UI;

/// <summary>Консольний інтерфейс користувача для роботи з бібліотекою.</summary>
public class LibraryMenu
{
    private readonly ILibraryService _service;

    /// <summary>Створює екземпляр консольного меню бібліотеки.</summary>
    public LibraryMenu(ILibraryService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    /// <summary>Запускає головний цикл обробки команд користувача.</summary>
    public void Run()
    {
        Console.WriteLine("=== Система обліку бібліотеки ===");
        string[] mainItems =
        {
            "1. Книги", "2. Читачі", "3. Видача й повернення",
            "4. Пошук", "5. Статистика", "6. Заповнити тестовими даними", "0. Вихід"
        };

        while (true)
        {
            Console.WriteLine("\n=== Головне меню ===");
            foreach (string item in mainItems) Console.WriteLine(item);

            if (!TryReadEnumChoice(out MainMenuOption choice))
            {
                if (Console.In.Peek() == -1) break;
                PrintError("Невірний пункт меню. Введіть число від 0 до 6.");
                continue;
            }
            if (choice == MainMenuOption.Exit)
            {
                Console.WriteLine("Роботу завершено. До побачення!");
                break;
            }
            ExecuteSafely(() => HandleMainOption(choice));
        }
    }

    private void HandleMainOption(MainMenuOption choice)
    {
        switch (choice)
        {
            case MainMenuOption.Books:
                RunSubmenu<BookMenuOption>("Керування книгами", new[] { "1. Список усіх книг", "2. Додати книгу", "3. Редагувати книгу", "4. Видалити книгу", "0. Назад" }, HandleBookOption);
                break;
            case MainMenuOption.Readers:
                RunSubmenu<ReaderMenuOption>("Керування читачами", new[] { "1. Список усіх читачів", "2. Додати читача", "3. Редагувати читача", "4. Видалити читача", "0. Назад" }, HandleReaderOption);
                break;
            case MainMenuOption.Loans:
                RunSubmenu<LoanMenuOption>("Видача й повернення книг", new[] { "1. Активні видачі", "2. Уся історія видач", "3. Видати книгу", "4. Повернути книгу", "0. Назад" }, HandleLoanOption);
                break;
            case MainMenuOption.Search:
                RunSearch();
                break;
            case MainMenuOption.Statistics:
                RunSubmenu<StatisticsMenuOption>("Статистика бібліотеки", new[] { "1. Топ-5 популярних книг", "2. Читачі з простроченням та штрафами", "3. Середня тривалість видачі", "4. Кількість видач за місяцями року", "0. Назад" }, HandleStatsOption);
                break;
            case MainMenuOption.SeedDemoData:
                _service.SeedSampleData(DateTime.Now);
                PrintSuccess("Тестові дані успішно додано.");
                break;
        }
    }

    private void RunSubmenu<TEnum>(string title, string[] items, Action<TEnum> handler) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.WriteLine($"\n--- {title} ---");
            foreach (string item in items) Console.WriteLine(item);

            if (!TryReadEnumChoice(out TEnum option))
            {
                if (Console.In.Peek() == -1) return;
                PrintError("Невірний пункт меню.");
                continue;
            }
            if (Convert.ToInt32(option) == 0) return;
            ExecuteSafely(() => handler(option));
        }
    }

    private void HandleBookOption(BookMenuOption option)
    {
        switch (option)
        {
            case BookMenuOption.ListAll:
                ShowBooks(_service.GetAllBooks(), "Фонд бібліотеки порожній.");
                break;
            case BookMenuOption.Add:
                _service.AddBook(new Book
                {
                    Isbn = ReadRequired("ISBN: "),
                    Title = ReadRequired("Назва: "),
                    Author = ReadRequired("Автор: "),
                    Year = ReadInt("Рік видання: "),
                    Genre = ReadRequired("Жанр: "),
                    Copies = ReadInt("Кількість примірників: ")
                });
                PrintSuccess("Книгу успішно додано.");
                break;
            case BookMenuOption.Edit:
                string isbn = ReadRequired("ISBN книги для редагування: ");
                Book b = _service.GetBookByIsbn(isbn) ?? throw new BookNotFoundException(isbn);
                Console.WriteLine("Залиште поле порожнім, щоб зберегти поточне значення.");
                _service.UpdateBook(new Book
                {
                    Isbn = b.Isbn,
                    Title = ReadWithDefault($"Назва [{b.Title}]: ", b.Title),
                    Author = ReadWithDefault($"Автор [{b.Author}]: ", b.Author),
                    Year = ReadIntWithDefault($"Рік [{b.Year}]: ", b.Year),
                    Genre = ReadWithDefault($"Жанр [{b.Genre}]: ", b.Genre),
                    Copies = ReadIntWithDefault($"Примірників [{b.Copies}]: ", b.Copies)
                });
                PrintSuccess("Дані книги оновлено.");
                break;
            case BookMenuOption.Remove:
                _service.RemoveBook(ReadRequired("ISBN книги для видалення: "));
                PrintSuccess("Книгу видалено.");
                break;
        }
    }

    private void HandleReaderOption(ReaderMenuOption option)
    {
        switch (option)
        {
            case ReaderMenuOption.ListAll:
                IReadOnlyList<Reader> readers = _service.GetAllReaders();
                if (readers.Count == 0) Console.WriteLine("Зареєстрованих читачів немає.");
                else foreach (Reader r in readers) Console.WriteLine(r);
                break;
            case ReaderMenuOption.Add:
                _service.AddReader(new Reader
                {
                    CardNumber = ReadInt("Номер читацького квитка: "),
                    FullName = ReadRequired("ПІБ: "),
                    Phone = ReadRequired("Телефон: "),
                    RegisteredAt = DateTime.Now
                });
                PrintSuccess("Читача зареєстровано.");
                break;
            case ReaderMenuOption.Edit:
                int card = ReadInt("Номер квитка читача: ");
                Reader rEdit = _service.GetReaderByCard(card) ?? throw new ReaderNotFoundException(card);
                Console.WriteLine("Залиште поле порожнім, щоб зберегти поточне значення.");
                _service.UpdateReader(new Reader
                {
                    CardNumber = rEdit.CardNumber,
                    FullName = ReadWithDefault($"ПІБ [{rEdit.FullName}]: ", rEdit.FullName),
                    Phone = ReadWithDefault($"Телефон [{rEdit.Phone}]: ", rEdit.Phone),
                    RegisteredAt = rEdit.RegisteredAt
                });
                PrintSuccess("Дані читача оновлено.");
                break;
            case ReaderMenuOption.Remove:
                _service.RemoveReader(ReadInt("Номер квитка для видалення: "));
                PrintSuccess("Читача видалено.");
                break;
        }
    }

    private void HandleLoanOption(LoanMenuOption option)
    {
        switch (option)
        {
            case LoanMenuOption.ListActive:
                ShowLoans(_service.GetActiveLoans(), "Активних видач немає.");
                break;
            case LoanMenuOption.ListAll:
                ShowLoans(_service.GetAllLoans(), "Історія видач порожня.");
                break;
            case LoanMenuOption.Issue:
                Loan loan = _service.IssueBook(ReadRequired("ISBN книги: "), ReadInt("Номер квитка: "), DateTime.Now);
                PrintSuccess($"Видачу #{loan.Id} оформлено. Повернути до {loan.DueAt:yyyy-MM-dd}.");
                break;
            case LoanMenuOption.Return:
                decimal fine = _service.ReturnBook(ReadInt("Номер видачі (ID): "), DateTime.Now);
                Console.WriteLine(fine > 0
                    ? $"Книгу повернено із простроченням. Штраф: {fine:F2} грн."
                    : "[ОК] Книгу повернено вчасно. Штраф відсутній.");
                break;
        }
    }

    private void HandleStatsOption(StatisticsMenuOption option)
    {
        switch (option)
        {
            case StatisticsMenuOption.TopBooks:
                IReadOnlyList<PopularBookStat> top = _service.GetTopPopularBooks(5);
                if (top.Count == 0) Console.WriteLine("Даних про видачі ще немає.");
                else for (int i = 0; i < top.Count; i++) Console.WriteLine($"{i + 1}. {top[i].Book.Title} ({top[i].Book.Author}) — видач: {top[i].LoanCount}");
                break;
            case StatisticsMenuOption.OverdueReaders:
                IReadOnlyList<OverdueReaderStat> overdue = _service.GetOverdueReaders(DateTime.Now);
                if (overdue.Count == 0) Console.WriteLine("Читачів із простроченими книгами немає.");
                else foreach (var x in overdue) Console.WriteLine($"Квиток #{x.Reader.CardNumber} {x.Reader.FullName} — прострочено: {x.OverdueCount}, штраф: {x.TotalFine:F2} грн");
                break;
            case StatisticsMenuOption.AverageDuration:
                Console.WriteLine($"Середня тривалість повернених видач: {_service.GetAverageLoanDurationDays():F2} дн.");
                break;
            case StatisticsMenuOption.MonthlyLoans:
                int year = ReadIntWithDefault($"Введіть рік [{DateTime.Now.Year}]: ", DateTime.Now.Year);
                Console.WriteLine($"Видачі за {year} рік:");
                foreach (var s in _service.GetMonthlyLoanCounts(year)) Console.WriteLine($"  {s.Month:D2}. {s.MonthName,-10}: {s.LoanCount}");
                break;
        }
    }

    private void RunSearch()
    {
        Console.WriteLine("\n--- Пошук книг ---");
        Console.Write("Частина назви або автора (Enter — пропустити): ");
        string? text = Console.ReadLine();
        int? year = ReadOptionalInt("Рік видання (Enter — пропустити): ");
        Console.Write("Жанр (Enter — пропустити): ");
        string? genre = Console.ReadLine();
        Console.Write("Сортувати за (1 - Назва, 2 - Автор, 3 - Рік): ");
        string sort = Console.ReadLine() ?? "1";

        IReadOnlyList<Book> results = _service.SearchBooks(text, year, genre, sort);
        ShowBooks(results, "За вашим запитом книг не знайдено.");
    }

    private void ShowBooks(IReadOnlyList<Book> books, string emptyMessage)
    {
        if (books.Count == 0) { Console.WriteLine(emptyMessage); return; }
        foreach (Book b in books) Console.WriteLine($"{b} (доступно: {_service.GetAvailableCopies(b.Isbn)})");
    }

    private static void ShowLoans(IReadOnlyList<Loan> loans, string emptyMessage)
    {
        if (loans.Count == 0) { Console.WriteLine(emptyMessage); return; }
        foreach (Loan l in loans) Console.WriteLine(l);
    }

    private static bool TryReadEnumChoice<TEnum>(out TEnum result) where TEnum : struct, Enum
    {
        Console.Write("> ");
        if (int.TryParse(Console.ReadLine(), out int value) && Enum.IsDefined(typeof(TEnum), value))
        {
            result = (TEnum)Enum.ToObject(typeof(TEnum), value);
            return true;
        }
        result = default;
        return false;
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            PrintError("Значення не може бути порожнім.");
        }
    }

    private static string ReadWithDefault(string prompt, string defaultValue)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? defaultValue : input.Trim();
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number)) return number;
            PrintError("Введіть коректне ціле число.");
        }
    }

    private static int ReadIntWithDefault(string prompt, int defaultValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return defaultValue;
            if (int.TryParse(input, out int number)) return number;
            PrintError("Введіть коректне ціле число або залиште поле порожнім.");
        }
    }

    private static int? ReadOptionalInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return null;
            if (int.TryParse(input, out int number)) return number;
            PrintError("Введіть коректне ціле число або натисніть Enter для пропуску.");
        }
    }

    private static void ExecuteSafely(Action action)
    {
        try { action(); }
        catch (LibraryException ex) { PrintError(ex.Message); }
        catch (Exception ex) { PrintError($"Непередбачена помилка: {ex.Message}"); }
    }

    private static void PrintError(string message) => Console.WriteLine($"[Помилка] {message}");
    private static void PrintSuccess(string message) => Console.WriteLine($"[ОК] {message}");
}
