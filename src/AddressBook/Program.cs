using AddressBook.Repositories;
using AddressBook.Services;
using AddressBook.UI;

// «Консольная адресная книга» — учебный проект по ТЗ.ПО.001-2026 (ГОСТ 19.201-78).
// Точка входа только собирает компоненты: хранилище → сервис → консольный интерфейс.

IContactRepository repository = new ContactRepository("contacts.json");
AddressBookService service = new(repository);
new ConsoleUi(service).Run();
