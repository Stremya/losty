# Losty
Платформа для потерянных и найденных вещей в учебных заведениях России

## Стек технологий
* **Язык и платформа:** C# / .NET 10
* **Интерфейс:** Avalonia UI
* **База данных:** Entity Framework Core + MS SQL Server

## Полезные ссылки
* [Макеты интерфейса в Figma](https://www.figma.com/design/45129H780uxqYJ5jPhBbDL/Losty?node-id=0-1&p=f&t=caFQiQIkS3KCNv3Q-0)
* [Техническое задание](https://docs.google.com/document/d/1y7ZLZgFsa1skX0PHOjBywl0fPOACtXfA/edit)
* [Доска задач в Trello](https://trello.com/b/vcd6KMzL/losty-project)
* [Тех документация проекта](https://docs.google.com/document/d/1-M1iRw5EwJQhkv7gCY965npToaI48vxzHUBdEsFEWFU/edit?hl=RU&tab=t.0)

## Как запустить проект локально
### 1. Подготовка среды
1. Установите **Visual Studio 2022-2026**
2. В Visual Studio установите расширение **Avalonia for Visual Studio**, после чего перезапустите IDE
3. Убедитесь, что установлен локальный сервер баз данных, а также **SSMS** при необходимости просмотра таблиц

### 2. Клонирование репозитория в Visual Studio
1. Откройте Visual Studio и на стартовом экране нажмите **Клоинрование репозитория**
2. Вставьте ссылку на репозиторий: `https://github.com/Stremya/losty.git` и нажмите **Клонировать**
3. В правом нижнем углу VS нажмите на текущую ветку (`main`) и переключитесь на ветку **`dev`**
4. В **Обозревателе решений** откройте файл решения **`Losty.slnx`**

### 3. Развертывание базы данных и запуск
1. Откройте консоль диспетчера пакетов: в верхнем меню выберите **Средства (Tools) -> Диспетчер пакетов NuGet -> Консоль диспетчера пакетов**
2. Выполните команду для автоматического создания базы данных и таблиц:
   ```powershell
   Update-Database
   ```
3. Нажмите **`F5`** (или кнопку запуска) для сборки и запуска приложения

## Команда проекта
* **Tech Lead / Architect / Developer** - Новиков Иван (GitHub: `@Stremya`),
* **UX / UI** - Нагаев Даниил (GitHub: `@danyalanister`),
* **Product Owner** - Филиппов Роман (GitHub: `@Stellarift`),
* **Scrum Master / Developer** - Будаев Алексей (GitHub: `@Cyberia-os`),
* **Analyst** - Халиулин Алексей (GitHub: `@K1r1ro`)


