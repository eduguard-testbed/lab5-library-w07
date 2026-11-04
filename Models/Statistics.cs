namespace Library.Models;

/// <summary>
/// Статистика популярності окремої книги за кількістю видач.
/// </summary>
/// <param name="Book">Книга, для якої пораховано статистику.</param>
/// <param name="LoanCount">Загальна кількість оформлених видач цієї книги.</param>
public record PopularBookStat(Book Book, int LoanCount);

/// <summary>
/// Інформація про читача з простроченими книгами та нарахованим штрафом.
/// </summary>
/// <param name="Reader">Читач із простроченням.</param>
/// <param name="OverdueCount">Кількість прострочених книг на руках.</param>
/// <param name="TotalFine">Загальна сума штрафу в гривнях.</param>
public record OverdueReaderStat(Reader Reader, int OverdueCount, decimal TotalFine);

/// <summary>
/// Кількість видач книг за конкретний місяць року.
/// </summary>
/// <param name="Month">Номер місяця від 1 до 12.</param>
/// <param name="MonthName">Назва місяця українською мовою.</param>
/// <param name="LoanCount">Кількість видач у цьому місяці.</param>
public record MonthlyLoanStat(int Month, string MonthName, int LoanCount);
