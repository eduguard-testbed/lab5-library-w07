namespace Library.Models;

/// <summary>Представляє зареєстрованого читача бібліотеки.</summary>
public class Reader
{
    /// <summary>Унікальний номер читацького квитка.</summary>
    public int CardNumber { get; set; }

    /// <summary>Повне ім'я читача (ПІБ).</summary>
    public string FullName { get; set; } = "";

    /// <summary>Контактний номер телефону читача.</summary>
    public string Phone { get; set; } = "";

    /// <summary>Дата реєстрації читача в бібліотеці.</summary>
    public DateTime RegisteredAt { get; set; }

    /// <summary>Повертає текстове представлення читача.</summary>
    public override string ToString() => $"Квиток #{CardNumber}: {FullName}, тел.: {Phone}, зареєстровано: {RegisteredAt:yyyy-MM-dd}";
}
