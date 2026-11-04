using Library.Models;

namespace Library.Services;

/// <summary>
/// Інтерфейс сервісу бізнес-логіки бібліотеки.
/// </summary>
public interface ILibraryService
{
    /// <summary>Додає нову книгу до фонду бібліотеки.</summary>
    /// <param name="book">Дані нової книги.</param>
    void AddBook(Book book);

    /// <summary>Оновлює інформацію про наявну книгу за її ISBN.</summary>
    /// <param name="book">Оновлені дані книги.</param>
    void UpdateBook(Book book);

    /// <summary>Видаляє книгу з фонду, якщо вона не видана читачам.</summary>
    /// <param name="isbn">ISBN книги для видалення.</param>
    void RemoveBook(string isbn);

    /// <summary>Реєструє нового читача в бібліотеці.</summary>
    /// <param name="reader">Дані нового читача.</param>
    void AddReader(Reader reader);

    /// <summary>Оновлює дані наявного читача.</summary>
    /// <param name="reader">Оновлені дані читача.</summary>
    void UpdateReader(Reader reader);

    /// <summary>Видаляє читача, якщо у нього немає неповернених книг.</summary>
    /// <param name="cardNumber">Номер читацького квитка.</param>
    void RemoveReader(int cardNumber);

    /// <summary>Оформлює видачу книги читачеві на 14 днів.</summary>
    /// <param name="isbn">ISBN книги.</param>
    /// <param name="cardNumber">Номер читацького квитка.</param>
    /// <param name="now">Поточна дата та час видачі.</param>
    /// <returns>Створений запис про видачу.</returns>
    Loan IssueBook(string isbn, int cardNumber, DateTime now);

    /// <summary>Реєструє повернення книги та нараховує штраф за прострочення.</summary>
    /// <param name="loanId">Ідентифікатор видачі.</param>
    /// <param name="now">Поточна дата та час повернення.</param>
    /// <returns>Сума штрафу в гривнях (0, якщо повернено вчасно).</returns>
    decimal ReturnBook(int loanId, DateTime now);

    /// <summary>Шукає книги за текстовим запитом, роком, жанром і сортує результат.</summary>
    /// <param name="text">Частина назви або автора (без урахування регістру).</param>
    /// <param name="year">Рік видання або <c>null</c>.</param>
    /// <param name="genre">Жанр або <c>null</c>.</param>
    /// <param name="sortBy">Поле сортування (назва, автор або рік).</param>
    /// <returns>Відсортований список знайдених книг.</returns>
    IReadOnlyList<Book> SearchBooks(string? text, int? year, string? genre, string sortBy);

    /// <summary>Повертає всі книги у фонді.</summary>
    IReadOnlyList<Book> GetAllBooks();

    /// <summary>Повертає книгу за ISBN або <c>null</c>, якщо її не знайдено.</summary>
    Book? GetBookByIsbn(string isbn);

    /// <summary>Повертає кількість доступних для видачі примірників книги.</summary>
    int GetAvailableCopies(string isbn);

    /// <summary>Повертає всіх зареєстрованих читачів.</summary>
    IReadOnlyList<Reader> GetAllReaders();

    /// <summary>Повертає читача за номером квитка або <c>null</c>.</summary>
    Reader? GetReaderByCard(int cardNumber);

    /// <summary>Повертає список усіх активних (неповернених) видач.</summary>
    IReadOnlyList<Loan> GetActiveLoans();

    /// <summary>Повертає повну історію видач.</summary>
    IReadOnlyList<Loan> GetAllLoans();

    /// <summary>Повертає до 5 найпопулярніших книг за кількістю видач.</summary>
    IReadOnlyList<PopularBookStat> GetTopPopularBooks(int count = 5);

    /// <summary>Повертає читачів із простроченими книгами та сумою штрафу.</summary>
    IReadOnlyList<OverdueReaderStat> GetOverdueReaders(DateTime now);

    /// <summary>Обчислює середню тривалість повернених видач у днях.</summary>
    double GetAverageLoanDurationDays();

    /// <summary>Повертає кількість видач за кожен місяць вказаного року.</summary>
    IReadOnlyList<MonthlyLoanStat> GetMonthlyLoanCounts(int year);

    /// <summary>Додає вигадані тестові дані, якщо бібліотека порожня.</summary>
    void SeedSampleData(DateTime now);
}
