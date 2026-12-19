# 📒 Address Book (Адресная книга)

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download)
[![C#](https://img.shields.io/badge/C%23-14-178600?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey)](#системные-требования)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)
[![Docs](https://img.shields.io/badge/docs-GOST%2019.201--78-blue)](docs/)

Консольная программа для ведения личного справочника контактов: добавляйте людей,
быстро находите нужный номер или почту, правите и удаляйте записи. Данные хранятся
в локальном файле и сохраняются автоматически — интернет не нужен.

## Возможности

- **Добавление контакта** с проверкой формата: фамилия и имя (до 100 символов), телефон строго `+7XXXXXXXXXX`, e-mail, необязательное примечание (до 500 символов)
- **Список контактов** с сортировкой по алфавиту и нумерацией для быстрых действий
- **Поиск** по подстроке фамилии или номера телефона без учёта регистра
- **Редактирование** любого поля и **удаление** контакта с подтверждением
- **Статистика**: всего контактов и сколько с заполненным примечанием
- **Автосохранение** в `contacts.json` (UTF-8) после каждой изменяющей операции, загрузка при старте

## Системные требования

| Компонент | Требование |
|---|---|
| ОС | Windows 10 (1909+) / Windows 11 / Ubuntu 22.04+ / macOS 13+ |
| Среда выполнения | .NET Runtime 10.0 (или .NET SDK 10.0 для сборки) |
| Процессор | от 1,4 ГГц (x64 / ARM64) |
| Память | от 512 МБ |
| Место на диске | от 200 МБ |

## Установка и запуск

Из исходного кода (нужен .NET SDK 10):

```bash
git clone https://github.com/<ваш-логин>/address-book.git
cd address-book/src/AddressBook
dotnet build   # предупреждений CS1591 быть не должно
dotnet run
```

Готовый исполняемый файл (нужен только .NET Runtime 10 на машине пользователя):

```bash
cd src/AddressBook
dotnet publish -c Release -r win-x64 --self-contained false
# запуск: bin/Release/net10.0/win-x64/publish/AddressBook.exe
```

## Использование

```text
Адресная книга. Команды:
1 — добавить контакт
...
Введите номер команды: 1
Фамилия и имя: Иванов Пётр
Телефон (+7XXXXXXXXXX): +79001234567
E-mail: p.ivanov@mail.ru
Примечание (необязательно): однокурсник
✓ Контакт добавлен: Иванов Пётр | +79001234567 | p.ivanov@mail.ru
```

Неверный ввод не роняет программу — она объясняет ошибку и ждёт повтор:

```text
Телефон (+7XXXXXXXXXX): 8 900 123-45-67
Ошибка: Телефон должен содержать 11 символов в формате +7XXXXXXXXXX, например +79001234567.
```

## Структура проекта

```text
.
├── README.md                ← этот файл
├── LICENSE                  ← MIT
├── src/AddressBook/         ← код (C# 14, net10.0) с XML-комментариями
│   ├── Models/              ← Contact, ContactField
│   ├── Repositories/        ← IContactRepository, ContactRepository (JSON)
│   ├── Services/            ← AddressBookService (валидация, поиск, статистика)
│   └── UI/                  ← ConsoleUi (меню команд)
└── docs/                    ← документация
    ├── tz.docx
    ├── user-guide.docx
    └── diagrams/            ← UML-диаграммы (drawio + png)
```

## Документация

| Документ | Описание |
|---|---|
| [Техническое задание](docs/tz.docx) | ТЗ по ГОСТ 19.201-78 (КТ1) |
| [Руководство пользователя](docs/user-guide.docx) | РП по ГОСТ 19.505-79 (КТ3) |
| [Диаграмма классов](docs/diagrams/class-diagram.png) | [.drawio](docs/diagrams/class-diagram.drawio) — исходник (КТ2) |
| [Диаграмма последовательности](docs/diagrams/sequence-diagram.png) | [.drawio](docs/diagrams/sequence-diagram.drawio) — сценарий «Добавление контакта» (КТ2) |

## Лицензия

MIT — см. [LICENSE](LICENSE).
