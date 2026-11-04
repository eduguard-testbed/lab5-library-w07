namespace Library.Exceptions;

/// <summary>Базовий виняток для помилок предметної області бібліотеки.</summary>
public class LibraryException : Exception
{
    /// <summary>Створює виняток із повідомленням.</summary>
    public LibraryException(string message) : base(message) { }

    /// <summary>Створює виняток із повідомленням та внутрішньою причиною.</summary>
    public LibraryException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>Виняток, коли книгу з указаним ISBN не знайдено.</summary>
public class BookNotFoundException : LibraryException
{
    /// <summary>Створює виняток для відсутньої книги.</summary>
    public BookNotFoundException(string isbn) : base($"Книгу з ISBN '{isbn}' не знайдено.") { }
}

/// <summary>Виняток, коли читача з указаним номером квитка не знайдено.</summary>
public class ReaderNotFoundException : LibraryException
{
    /// <summary>Створює виняток для відсутнього читача.</summary>
    public ReaderNotFoundException(int cardNumber) : base($"Читача з квитком #{cardNumber} не знайдено.") { }
}

/// <summary>Виняток, коли запис про видачу не знайдено.</summary>
public class LoanNotFoundException : LibraryException
{
    /// <summary>Створює виняток для відсутньої видачі.</summary>
    public LoanNotFoundException(int loanId) : base($"Видачу з номером #{loanId} не знайдено.") { }
}

/// <summary>Виняток при спробі додати дублікат книги або читача.</summary>
public class DuplicateEntityException : LibraryException
{
    /// <summary>Створює виняток дублювання сутності.</summary>
    public DuplicateEntityException(string message) : base(message) { }
}

/// <summary>Виняток при некоректних вхідних даних.</summary>
public class LibraryValidationException : LibraryException
{
    /// <summary>Створює виняток валідації.</summary>
    public LibraryValidationException(string message) : base(message) { }
}

/// <summary>Виняток при порушенні бізнес-правил бібліотеки.</summary>
public class BusinessRuleException : LibraryException
{
    /// <summary>Створює виняток порушення бізнес-правила.</summary>
    public BusinessRuleException(string message) : base(message) { }
}
