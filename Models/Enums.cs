namespace Library.Models;

/// <summary>Пункти головного меню застосунку.</summary>
public enum MainMenuOption
{
    Exit = 0,
    Books = 1,
    Readers = 2,
    Loans = 3,
    Search = 4,
    Statistics = 5,
    SeedDemoData = 6
}

/// <summary>Пункти підменю керування книгами.</summary>
public enum BookMenuOption
{
    Back = 0,
    ListAll = 1,
    Add = 2,
    Edit = 3,
    Remove = 4
}

/// <summary>Пункти підменю керування читачами.</summary>
public enum ReaderMenuOption
{
    Back = 0,
    ListAll = 1,
    Add = 2,
    Edit = 3,
    Remove = 4
}

/// <summary>Пункти підменю видачі та повернення книг.</summary>
public enum LoanMenuOption
{
    Back = 0,
    ListActive = 1,
    ListAll = 2,
    Issue = 3,
    Return = 4
}

/// <summary>Пункти підменю статистики.</summary>
public enum StatisticsMenuOption
{
    Back = 0,
    TopBooks = 1,
    OverdueReaders = 2,
    AverageDuration = 3,
    MonthlyLoans = 4
}

/// <summary>Доступні поля для сортування результатів пошуку книг.</summary>
public enum BookSortField
{
    Title = 1,
    Author = 2,
    Year = 3
}
