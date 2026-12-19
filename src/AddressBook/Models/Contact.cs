namespace AddressBook.Models;

/// <summary>
/// Контакт пользователя: фамилия и имя, телефон, e-mail и необязательное примечание.
/// </summary>
/// <remarks>
/// Класс данных без бизнес-логики: экземпляры сериализуются <c>System.Text.Json</c>
/// в файл contacts.json (поля camelCase: fullName, phone, email, note).
/// Ограничения на значения полей задаёт <see cref="AddressBook.Services.AddressBookService"/>
/// при вводе (п. 4.1.1 ТЗ.ПО.001-2026).
/// </remarks>
public sealed class Contact
{
    /// <summary>
    /// Фамилия и имя контакта.
    /// </summary>
    /// <value>
    /// Строка длиной от 1 до 100 символов. Пустой быть не может;
    /// допустимы любые символы, кроме управляющих.
    /// </value>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона.
    /// </summary>
    /// <value>
    /// Строка из ровно 11 символов в формате <c>+7XXXXXXXXXX</c>
    /// (+7 и десять цифр). Формат проверяется при добавлении и редактировании.
    /// </value>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Адрес электронной почты.
    /// </summary>
    /// <value>
    /// Строка с ровно одним символом «@» и не менее чем одной точкой «.» после него,
    /// без пробелов (например p.ivanov@mail.ru).
    /// </value>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Свободное примечание к контакту.
    /// </summary>
    /// <value>Строка длиной от 0 до 500 символов. Пустая строка означает «не заполнено».</value>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// Возвращает контактную информацию одной строкой для вывода в консоль.
    /// </summary>
    /// <returns>Строка вида «Иванов Пётр | +79001234567 | p.ivanov@mail.ru».</returns>
    public override string ToString() => $"{FullName} | {Phone} | {Email}";
}
