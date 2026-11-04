using System.Text;
using Library.Exceptions;
using Library.Services;
using Library.Storage;
using Library.UI;

namespace Library;

/// <summary>
/// Точка входу до консольного застосунку обліку бібліотеки.
/// </summary>
public static class Program
{
    /// <summary>
    /// Ініціалізує залежності та запускає головне меню застосунку.
    /// </summary>
    public static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            IRepository repository = new JsonRepository("library_data.json");
            ILibraryService service = new LibraryService(repository);
            var menu = new LibraryMenu(service);
            menu.Run();
        }
        catch (LibraryException ex)
        {
            Console.WriteLine($"[Помилка ініціалізації] {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Критична помилка] {ex.Message}");
        }
    }
}
