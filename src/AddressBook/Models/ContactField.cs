namespace AddressBook.Models;

/// <summary>
/// Поле контакта, которое пользователь может изменить через меню (п. 4.1.4 ТЗ).
/// </summary>
public enum ContactField
{
    /// <summary>Фамилия и имя.</summary>
    FullName,

    /// <summary>Телефон.</summary>
    Phone,

    /// <summary>Электронная почта.</summary>
    Email,

    /// <summary>Примечание.</summary>
    Note,
}
