using System.Text.Encodings.Web;
using System.Text.Json;
using Library.Exceptions;

namespace Library.Storage;

/// <summary>Реалізація сховища бібліотеки на основі JSON-файлу.</summary>
public class JsonRepository : IRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>Ініціалізує JSON-сховище за вказаним шляхом до файлу.</summary>
    public JsonRepository(string filePath = "library_data.json")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new LibraryValidationException("Шлях до файлу сховища не може бути порожнім.");

        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    /// <summary>Завантажує дані бібліотеки з JSON-файлу.</summary>
    public LibraryData Load()
    {
        if (!File.Exists(_filePath)) return new LibraryData();

        try
        {
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new LibraryData();
            return JsonSerializer.Deserialize<LibraryData>(json, _jsonOptions) ?? new LibraryData();
        }
        catch (JsonException ex)
        {
            throw new LibraryException($"Помилка формату JSON у файлі '{_filePath}': {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new LibraryException($"Не вдалося прочитати файл '{_filePath}': {ex.Message}", ex);
        }
    }

    /// <summary>Зберігає дані бібліотеки у JSON-файл.</summary>
    public void Save(LibraryData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(_filePath, JsonSerializer.Serialize(data, _jsonOptions));
        }
        catch (IOException ex)
        {
            throw new LibraryException($"Не вдалося зберегти дані у файл '{_filePath}': {ex.Message}", ex);
        }
    }
}
