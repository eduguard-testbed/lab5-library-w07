namespace Library.Models;

/// <summary>Представляє запис про видачу книги читачеві.</summary>
public class Loan
{
    /// <summary>Унікальний ідентифікатор видачі.</summary>
    public int Id { get; set; }

    /// <summary>ISBN виданої книги.</summary>
    public string Isbn { get; set; } = "";

    /// <summary>Номер читацького квитка.</summary>
    public int CardNumber { get; set; }

    /// <summary>Дата та час видачі книги.</summary>
    public DateTime IssuedAt { get; set; }

    /// <summary>Гранична дата повернення книги без штрафу.</summary>
    public DateTime DueAt { get; set; }

    /// <summary>Фактична дата повернення або <c>null</c>, якщо книга ще на руках.</summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>Показує, чи була книга вже повернена.</summary>
    public bool IsReturned => ReturnedAt.HasValue;

    /// <summary>Перевіряє, чи є видача простроченою станом на вказану дату.</summary>
    public bool IsOverdue(DateTime currentDate) => !IsReturned && currentDate.Date > DueAt.Date;

    /// <summary>Повертає текстове представлення видачі.</summary>
    public override string ToString()
    {
        string status = ReturnedAt.HasValue ? $"повернено {ReturnedAt.Value:yyyy-MM-dd}" : $"на руках (до {DueAt:yyyy-MM-dd})";
        return $"Видача #{Id}: ISBN {Isbn}, квиток #{CardNumber}, видано {IssuedAt:yyyy-MM-dd}, {status}";
    }
}
