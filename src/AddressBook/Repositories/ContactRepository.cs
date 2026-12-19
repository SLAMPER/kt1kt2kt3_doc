using System.Text.Json;
using AddressBook.Models;

namespace AddressBook.Repositories;

/// <summary>
/// Файловое хранилище контактов: список сериализуется в JSON-файл в кодировке UTF-8.
/// </summary>
/// <remarks>
/// Реализация <see cref="IContactRepository"/> на System.Text.Json (без сторонних пакетов).
/// Файл перезаписывается целиком после каждой изменяющей операции; формат — по п. 4.5.3 ТЗ.
/// </remarks>
public sealed class ContactRepository : IContactRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _filePath;
    private readonly List<Contact> _contacts = [];

    /// <summary>
    /// Создаёт хранилище и сразу загружает существующий файл данных.
    /// </summary>
    /// <param name="filePath">
    /// Путь к JSON-файлу (например <c>"contacts.json"</c> — рабочий каталог программы).
    /// Файл может отсутствовать: тогда хранилище стартует пустым (п. 4.2.3 ТЗ).
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="filePath"/> пуст или состоит только из пробелов.
    /// </exception>
    public ContactRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу данных не может быть пустым.", nameof(filePath));

        _filePath = filePath;
        LoadFromFile();
    }

    /// <inheritdoc />
    public IReadOnlyList<Contact> GetAll() => _contacts;

    /// <inheritdoc />
    public void Add(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        _contacts.Add(contact);
        Save();
    }

    /// <inheritdoc />
    public void Remove(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        if (_contacts.Remove(contact))
            Save();
    }

    /// <inheritdoc />
    public void Save() =>
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_contacts, JsonOptions));

    /// <summary>
    /// Читает файл данных. Отсутствующий или повреждённый JSON трактуется как пустой список,
    /// повреждённый файл не перезаписывается до первой изменяющей операции (п. 4.2.4 ТЗ).
    /// </summary>
    private void LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return;

        try
        {
            List<Contact>? loaded =
                JsonSerializer.Deserialize<List<Contact>>(File.ReadAllText(_filePath), JsonOptions);

            if (loaded is not null)
                _contacts.AddRange(loaded);
        }
        catch (JsonException)
        {
            Console.WriteLine("Файл данных повреждён, начало с пустым списком.");
        }
    }
}
