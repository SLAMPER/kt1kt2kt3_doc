using AddressBook.Models;
using AddressBook.Services;

namespace AddressBook.UI;

/// <summary>
/// Консольный интерфейс программы: меню команд, ввод данных, вывод результатов,
/// перехват ошибок (работа продолжается без аварийного завершения — п. 4.2.1 и 4.2.6 ТЗ).
/// </summary>
/// <remarks>
/// Класс ничего не знает о формате хранения данных: он только передаёт строки,
/// введённые пользователем, в <see cref="AddressBookService"/>, а исключения сервиса
/// печатает как сообщения об ошибке.
/// </remarks>
public sealed class ConsoleUi
{
    private readonly AddressBookService _service;

    /// <summary>
    /// Создаёт интерфейс для работы с указанным сервисом адресной книги.
    /// </summary>
    /// <param name="service">Сервис бизнес-логики. Не может быть <c>null</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="service"/> равно <c>null</c>.</exception>
    public ConsoleUi(AddressBookService service) =>
        _service = service ?? throw new ArgumentNullException(nameof(service));

    /// <summary>
    /// Запускает главный цикл меню: 1 — добавить, 2 — список, 3 — поиск,
    /// 4 — изменить, 5 — удалить, 6 — статистика, 0 — выход (п. 4.1.8 ТЗ).
    /// </summary>
    /// <remarks>
    /// Метод завершает работу только по команде 0 или при закрытии потока ввода
    /// (Ctrl+Z / отключение терминала). Нажатие Ctrl+C помечает обработку как выполненную
    /// и выводит «Работа прервана пользователем», цикл продолжается.
    /// </remarks>
    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            Console.WriteLine();
            Console.WriteLine("Работа прервана пользователем.");
        };

        while (true)
        {
            ShowMenu();
            string? command = Console.ReadLine();

            if (command is null)
                break;

            try
            {
                switch (command.Trim())
                {
                    case "0":
                        Console.WriteLine("До свидания.");
                        return;
                    case "1":
                        PromptAdd();
                        break;
                    case "2":
                        ShowContacts();
                        break;
                    case "3":
                        PromptSearch();
                        break;
                    case "4":
                        PromptUpdate();
                        break;
                    case "5":
                        PromptDelete();
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 6.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException or FormatException or InvalidOperationException or IOException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private void ShowMenu() =>
        Console.WriteLine("\nАдресная книга. Команды:\n" +
                          "1 — добавить контакт\n2 — список контактов\n3 — поиск\n" +
                          "4 — изменить поле\n5 — удалить контакт\n6 — статистика\n0 — выход");

    private void PromptAdd()
    {
        Console.WriteLine("Новый контакт (пустая строка в поле фамилии — отмена).");
        string fullName = Read("Фамилия и имя: ");

        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("Добавление отменено.");
            return;
        }

        string phone = Read("Телефон (+7XXXXXXXXXX): ");
        string email = Read("E-mail: ");
        string note = Read("Примечание (необязательно): ");

        Contact added = _service.AddContact(fullName, phone, email, note);
        Console.WriteLine($"✓ Контакт добавлен: {added}");
    }

    private void ShowContacts()
    {
        IReadOnlyList<Contact> contacts = _service.GetContacts();

        if (contacts.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        PrintList(contacts);
        Console.WriteLine($"Всего контактов: {contacts.Count}");
    }

    private void PromptSearch()
    {
        string query = Read("Строка поиска (фамилия или часть телефона): ");
        IReadOnlyList<(int Number, Contact Contact)> found = _service.Search(query);

        if (found.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }

        Console.WriteLine($"Найдено записей: {found.Count}");
        PrintList(found);
    }

    private void PromptUpdate()
    {
        ShowContacts();
        int number = ReadNumber("№ контакта для изменения: ");

        Console.WriteLine("Поле: 1 — фамилия и имя, 2 — телефон, 3 — e-mail, 4 — примечание.");
        int fieldNumber = ReadNumber("Номер поля: ");

        ContactField field = fieldNumber switch
        {
            1 => ContactField.FullName,
            2 => ContactField.Phone,
            3 => ContactField.Email,
            4 => ContactField.Note,
            _ => throw new FormatException("Поле должно быть номером от 1 до 4."),
        };

        string value = Read("Новое значение: ");
        Contact updated = _service.UpdateContact(number, field, value);
        Console.WriteLine($"✓ Изменено: {updated}");
    }

    private void PromptDelete()
    {
        ShowContacts();
        int number = ReadNumber("№ контакта для удаления: ");
        string answer = Read("Удалить контакт? Введите y для подтверждения: ");

        if (!string.Equals(answer.Trim(), "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        Contact deleted = _service.DeleteContact(number);
        Console.WriteLine($"✓ Удалён контакт: {deleted}");
    }

    private void ShowStatistics()
    {
        (int Total, int WithNotes) stats = _service.GetStatistics();
        Console.WriteLine($"Всего контактов: {stats.Total}. С заполненным примечанием: {stats.WithNotes}.");
    }

    private static void PrintList(IEnumerable<(int Number, Contact Contact)> items)
    {
        Console.WriteLine("№   Фамилия и имя            Телефон          E-mail                   Примечание");
        foreach ((int number, Contact contact) in items)
            Console.WriteLine(
                $"{number,-4}{contact.FullName,-25}{contact.Phone,-17}{contact.Email,-25}{contact.Note}");
    }

    private static void PrintList(IReadOnlyList<Contact> contacts)
    {
        for (int i = 0; i < contacts.Count; i++)
            Console.WriteLine($"{i + 1,-4}{contacts[i].FullName,-25}{contacts[i].Phone,-17}" +
                              $"{contacts[i].Email,-25}{contacts[i].Note}");
    }

    private static string Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static int ReadNumber(string prompt)
    {
        string input = Read(prompt);

        if (!int.TryParse(input, out int number))
            throw new FormatException("Введите целое число.");

        return number;
    }
}
