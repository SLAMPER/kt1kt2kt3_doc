using AddressBook.Models;

namespace AddressBook.Repositories;

/// <summary>
/// Контракт хранилища контактов: получение, добавление, удаление записей и сохранение на носитель.
/// </summary>
/// <remarks>
/// Интерфейс введён, чтобы бизнес-логика (<c>AddressBookService</c>) не зависела от способа
/// хранения данных: файловое хранилище <see cref="ContactRepository"/> можно заменить
/// на базу данных или хранилище в памяти без изменения остальных классов.
/// </remarks>
public interface IContactRepository
{
    /// <summary>
    /// Возвращает все контакты хранилища в порядке их добавления.
    /// </summary>
    /// <returns>
    /// Список всех контактов. Если контактов нет — пустой список, но не <c>null</c>.
    /// </returns>
    IReadOnlyList<Contact> GetAll();

    /// <summary>
    /// Добавляет контакт в хранилище и сразу сохраняет список на носитель (п. 4.1.6 ТЗ).
    /// </summary>
    /// <param name="contact">
    /// Контакт с уже прошедшими валидацию полями (валидация — ответственность сервиса).
    /// Не может быть <c>null</c>.
    /// </param>
    /// <exception cref="ArgumentNullException">Параметр <paramref name="contact"/> равен <c>null</c>.</exception>
    void Add(Contact contact);

    /// <summary>
    /// Удаляет контакт из хранилища и сохраняет список на носитель.
    /// </summary>
    /// <param name="contact">
    /// Удаляемый объект (тот же экземпляр, что выдан <see cref="GetAll"/>).
    /// Если контакта в хранилище нет — метод ничего не делает.
    /// </param>
    /// <exception cref="ArgumentNullException">Параметр <paramref name="contact"/> равен <c>null</c>.</exception>
    void Remove(Contact contact);

    /// <summary>
    /// Перезаписывает файл хранилища текущим списком контактов.
    /// Вызывается после любой изменяющей операции; доступен отдельно,
    /// чтобы сервис мог сохранить результат редактирования поля.
    /// </summary>
    void Save();
}
