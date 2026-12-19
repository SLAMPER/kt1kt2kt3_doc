using System.Text.RegularExpressions;
using AddressBook.Models;
using AddressBook.Repositories;

namespace AddressBook.Services;

/// <summary>
/// Бизнес-логика адресной книги: валидация полей, добавление, поиск, редактирование,
/// удаление контактов и статистика.
/// </summary>
/// <remarks>
/// Все правила ввода соответствуют п. 4.1 и 4.2 ТЗ.ПО.001-2026: фамилия и имя — от 1 до 100 символов,
/// телефон — формат <c>+7XXXXXXXXXX</c>, e-mail — ровно один «@» и точка после него, примечание — до 500 символов.
/// Нарушение любого правила — <see cref="ArgumentException"/> с понятным сообщением;
/// интерфейс программы перехватывает исключение и продолжает работу (п. 4.2.1 ТЗ).
/// </remarks>
public sealed partial class AddressBookService
{
    private const int MaxNameLength = 100;
    private const int MaxNoteLength = 500;

    [GeneratedRegex(@"^\+7\d{10}$")]
    private static partial Regex PhonePattern();

    private readonly IContactRepository _repository;

    /// <summary>
    /// Создаёт сервис поверх указанного хранилища контактов.
    /// </summary>
    /// <param name="repository">
    /// Хранилище данных. Обычно <see cref="ContactRepository"/>, но возможна любая
    /// реализация <see cref="IContactRepository"/> — например, хранилище в памяти для тестов.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="repository"/> равно <c>null</c>.</exception>
    public AddressBookService(IContactRepository repository) =>
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    /// <summary>
    /// Добавляет новый контакт: проверяет формат полей, отклоняет дубликаты
    /// и сохраняет обновлённый список в файл.
    /// </summary>
    /// <param name="fullName">
    /// Фамилия и имя: от 1 до 100 символов (пробелы по краям отбрасываются).
    /// </param>
    /// <param name="phone">
    /// Телефон: ровно 11 символов в формате <c>+7XXXXXXXXXX</c>, например <c>+79001234567</c>.
    /// </param>
    /// <param name="email">
    /// Электронная почта: ровно один «@» (не в начале), не менее одной точки после «@», без пробелов.
    /// </param>
    /// <param name="note">
    /// Примечание: от 0 до 500 символов. Необязательный параметр (по умолчанию — пустая строка).
    /// </param>
    /// <returns>Добавленный контакт с уже сохранёнными (обрезанными по краям) значениями полей.</returns>
    /// <exception cref="ArgumentException">
    /// Любое поле не проходит проверку формата, либо в списке уже есть контакт
    /// с таким же телефоном или e-mail (п. 4.2.5 ТЗ).
    /// </exception>
    /// <example>
    /// <code>
    /// IContactRepository repository = new ContactRepository("contacts.json");
    /// var service = new AddressBookService(repository);
    ///
    /// Contact added = service.AddContact("Иванов Пётр", "+79001234567", "p.ivanov@mail.ru", "однокурсник");
    /// // added.Phone == "+79001234567"; файл contacts.json обновлён
    ///
    /// // service.AddContact("Петров", "79001234567", "a@b.ru");
    /// // ArgumentException: телефон должен быть в формате +7XXXXXXXXXX
    /// </code>
    /// </example>
    public Contact AddContact(string fullName, string phone, string email, string note = "")
    {
        string name = ValidateFullName(fullName);
        string checkedPhone = ValidatePhone(phone);
        string checkedEmail = ValidateEmail(email);
        string checkedNote = ValidateNote(note);

        EnsureNotDuplicate(checkedPhone, checkedEmail, exclude: null);

        var contact = new Contact
        {
            FullName = name,
            Phone = checkedPhone,
            Email = checkedEmail,
            Note = checkedNote,
        };

        _repository.Add(contact);
        return contact;
    }

    /// <summary>
    /// Возвращает все контакты, отсортированные по фамилии и имени (без учёта регистра) — п. 4.1.2 ТЗ.
    /// </summary>
    /// <returns>
    /// Отсортированный список; пустой список, если контактов нет.
    /// Порядковый номер контакта в меню — это его позиция в этом списке плюс один.
    /// </returns>
    public IReadOnlyList<Contact> GetContacts() =>
        _repository.GetAll()
                   .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
                   .ToList();

    /// <summary>
    /// Ищет контакты по подстроке фамилии/имени или номера телефона без учёта регистра — п. 4.1.3 ТЗ.
    /// </summary>
    /// <param name="query">
    /// Искомая подстрока: непустая строка (например «иван» найдёт «Иванов Пётр»;
    /// «900» найдёт все номера, содержащие «900»).
    /// </param>
    /// <returns>
    /// Найденные пары «порядковый номер + контакт». Номер берётся из отсортированного
    /// общего списка, поэтому по нему можно сразу редактировать или удалять запись.
    /// Если совпадений нет — пустой список.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="query"/> пуст или только из пробелов.</exception>
    public IReadOnlyList<(int Number, Contact Contact)> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Строка поиска не может быть пустой.", nameof(query));

        string trimmed = query.Trim();

        return GetContacts()
            .Select((contact, index) => (Number: index + 1, Contact: contact))
            .Where(item =>
                item.Contact.FullName.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                item.Contact.Phone.Contains(trimmed, StringComparison.Ordinal))
            .ToList();
    }

    /// <summary>
    /// Изменяет одно поле контакта по его порядковому номеру с повторной валидацией — п. 4.1.4 ТЗ.
    /// </summary>
    /// <param name="number">
    /// Порядковый номер контакта в отсортированном списке (см. <see cref="GetContacts"/>), от 1 и далее.
    /// </param>
    /// <param name="field">Изменяемое поле (см. <see cref="ContactField"/>).</param>
    /// <param name="value">
    /// Новое значение; проверяется по тем же правилам, что и при добавлении (п. 4.1.1 ТЗ).
    /// </param>
    /// <returns>Изменённый контакт (изменён также и файл данных).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="number"/> меньше 1 или больше количества контактов.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Новое значение не проходит проверку формата или совпадает с телефоном/e-mail другого контакта.
    /// </exception>
    public Contact UpdateContact(int number, ContactField field, string value)
    {
        Contact contact = GetByNumber(number);
        string previousPhone = contact.Phone;
        string previousEmail = contact.Email;

        switch (field)
        {
            case ContactField.FullName:
                contact.FullName = ValidateFullName(value);
                break;
            case ContactField.Phone:
                contact.Phone = ValidatePhone(value);
                break;
            case ContactField.Email:
                contact.Email = ValidateEmail(value);
                break;
            case ContactField.Note:
                contact.Note = ValidateNote(value);
                break;
        }

        if (contact.Phone != previousPhone || contact.Email != previousEmail)
            EnsureNotDuplicate(contact.Phone, contact.Email, exclude: contact);

        _repository.Save();
        return contact;
    }

    /// <summary>
    /// Удаляет контакт по его порядковому номеру и сохраняет обновлённый список в файл — п. 4.1.5 ТЗ.
    /// </summary>
    /// <param name="number">
    /// Порядковый номер контакта в отсортированном списке (см. <see cref="GetContacts"/>), от 1 и далее.
    /// Подтверждение удаления запрашивает интерфейс, а не сервис.
    /// </param>
    /// <returns>Удалённый контакт (нужен для сообщения «Удалён: ...» в консоли).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="number"/> меньше 1 или больше количества контактов.
    /// </exception>
    public Contact DeleteContact(int number)
    {
        Contact contact = GetByNumber(number);
        _repository.Remove(contact);
        return contact;
    }

    /// <summary>
    /// Возвращает статистику справочника: общее число контактов и число заполненных примечаний — п. 4.1.9 ТЗ.
    /// </summary>
    /// <returns>
    /// Кортеж <c>(Total, WithNotes)</c>: всего контактов и сколько из них имеют непустое поле «Примечание».
    /// </returns>
    public (int Total, int WithNotes) GetStatistics()
    {
        IReadOnlyList<Contact> all = _repository.GetAll();
        return (all.Count, all.Count(c => !string.IsNullOrWhiteSpace(c.Note)));
    }

    private Contact GetByNumber(int number)
    {
        IReadOnlyList<Contact> sorted = GetContacts();

        if (number < 1 || number > sorted.Count)
            throw new ArgumentOutOfRangeException(
                nameof(number),
                $"Порядковый номер должен быть от 1 до {sorted.Count}.");

        return sorted[number - 1];
    }

    private static string ValidateFullName(string fullName)
    {
        string trimmed = (fullName ?? string.Empty).Trim();

        if (trimmed.Length is < 1 or > MaxNameLength)
            throw new ArgumentException(
                $"Фамилия и имя должны содержать от 1 до {MaxNameLength} символов.");

        return trimmed;
    }

    private static string ValidatePhone(string phone)
    {
        string trimmed = (phone ?? string.Empty).Trim();

        if (!PhonePattern().IsMatch(trimmed))
            throw new ArgumentException(
                "Телефон должен содержать 11 символов в формате +7XXXXXXXXXX, например +79001234567.");

        return trimmed;
    }

    private static string ValidateEmail(string email)
    {
        string trimmed = (email ?? string.Empty).Trim();
        int at = trimmed.IndexOf('@', StringComparison.Ordinal);

        bool hasDotAfterAt =
            at >= 0 &&
            trimmed.IndexOf('@', at + 1, trimmed.Length - at - 1) < 0 &&
            trimmed.IndexOf('.', at + 1, trimmed.Length - at - 1) > 0 &&
            trimmed.IndexOf(' ') < 0;

        if (!hasDotAfterAt)
            throw new ArgumentException(
                "E-mail должен содержать ровно один «@» и хотя бы одну «.» после него, без пробелов.");

        return trimmed;
    }

    private static string ValidateNote(string note)
    {
        string trimmed = (note ?? string.Empty).Trim();

        if (trimmed.Length > MaxNoteLength)
            throw new ArgumentException($"Примечание не должно превышать {MaxNoteLength} символов.");

        return trimmed;
    }

    private void EnsureNotDuplicate(string phone, string email, Contact? exclude)
    {
        bool duplicate = _repository.GetAll().Any(c =>
            !ReferenceEquals(c, exclude) && (c.Phone == phone || c.Email == email));

        if (duplicate)
            throw new ArgumentException("Контакт с таким телефоном или e-mail уже существует.");
    }
}
