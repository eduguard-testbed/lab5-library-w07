using Library.Models;

namespace Library.Storage;

/// <summary>
/// Інтерфейс сховища для завантаження та збереження даних бібліотеки.
/// </summary>
public interface IRepository
{
    /// <summary>
    /// Завантажує дані бібліотеки зі сховища.
    /// </summary>
    /// <returns>Об'єкт <see cref="LibraryData"/> з книгами, читачами та видачами.</returns>
    LibraryData Load();

    /// <summary>
    /// Зберігає поточний стан даних бібліотеки у сховище.
    /// </summary>
    /// <param name="data">Дані бібліотеки для збереження.</param>
    void Save(LibraryData data);
}

/// <summary>
/// Контейнер усіх сутностей бібліотеки для серіалізації.
/// </summary>
public class LibraryData
{
    /// <summary>
    /// Список книг у фонді бібліотеки.
    /// </summary>
    public List<Book> Books { get; set; } = new();

    /// <summary>
    /// Список зареєстрованих читачів.
    /// </summary>
    public List<Reader> Readers { get; set; } = new();

    /// <summary>
    /// Список усіх оформлених видач книг.
    /// </summary>
    public List<Loan> Loans { get; set; } = new();
}
