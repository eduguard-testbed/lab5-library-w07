namespace Library.Models;

/// <summary>Представляє книгу в бібліотечному фонді.</summary>
public class Book
{
    /// <summary>Унікальний міжнародний стандартний номер книги (ISBN).</summary>
    public string Isbn { get; set; } = "";

    /// <summary>Назва книги.</summary>
    public string Title { get; set; } = "";

    /// <summary>Автор книги.</summary>
    public string Author { get; set; } = "";

    /// <summary>Рік видання книги.</summary>
    public int Year { get; set; }

    /// <summary>Літературний жанр книги.</summary>
    public string Genre { get; set; } = "";

    /// <summary>Загальна кількість примірників книги у бібліотеці.</summary>
    public int Copies { get; set; }

    /// <summary>Повертає короткий текстовий опис книги.</summary>
    public override string ToString() => $"[{Isbn}] \"{Title}\" — {Author} ({Year}, {Genre}), примірників: {Copies}";
}
