# Библиотека

Учебный проект по коллективной разработке приложений. Предметная область — каталог библиотеки, экземпляры книг и их выдача.

- `src/Library.Lending` — бизнес-правила выдачи.
- `src/Library.Data` — адаптеры доступа к данным. Каталог и учебная таблица пользователей работают через EF Core и SQLite.
- `src/Library.Api` — HTTP-интерфейс.
- `src/InterfacesDemo` — консольные примеры интерфейсов, полиморфизма и ISP.
- `src/CatalogDemo` — CRUD каталога, поиск по автору и Unit of Work.

Для запуска нужен .NET 10 SDK.

```powershell
dotnet build Library.slnx
dotnet run --project src/Library.Api --urls http://127.0.0.1:5095
```

Консольные примеры запускаются командами `dotnet run --project src/InterfacesDemo` и `dotnet run --project src/CatalogDemo`. Второй пример использует отдельную SQLite-базу в памяти с таблицами Book, Author и BookAuthor. Проектная схема из 12 таблиц доступна в `design/library-schema.sql`.

Локальный API использует отдельную базу `users.db` с таблицей `User`. Доступны POST /user, GET /user/{id}, PUT /user/{id} и DELETE /user/{id}. Для проверки выполните `python examples/check_api.py` при запущенном API. Учебный CRUD предназначен для локального запуска с тестовыми данными. В составе работы не предусмотрены вход, авторизация или проверка реальных паролей.

## Модели и тесты

Файл `design/library.drawio` включает ER-диаграмму, компоненты и IDEF0 A-0, A0, A1, A2, A3.

```powershell
dotnet test Library.slnx --collect "XPlat Code Coverage" --settings tests/coverage.runsettings --results-directory TestResults
python tools/coverage_summary.py TestResults --require-full
dotnet run --project bench/LendingBench --configuration Release
```

Порог относится к модулю бизнес-логики выдачи `Library.Lending`. Производительность измеряется на выдаче с тестовым хранилищем без базы и HTTP. GitHub Actions собирает проект и публикует результаты тестов для push и pull request.

## Как проверить решение

Для запуска проверок нужны .NET 10 SDK и Python 3.10+ без сторонних пакетов. Выполняйте команды из корня проекта. Для повторного замера покрытия используйте новый каталог результатов.

1. `dotnet restore Library.slnx --configfile NuGet.Config`
2. `dotnet build Library.slnx -c Release --no-restore`
3. `python tools/check_schema.py` проверяет 12 таблиц, ссылки и ограничения на синтетических данных в памяти.
4. `dotnet test Library.slnx -c Release --no-build --collect "XPlat Code Coverage" --settings tests/coverage.runsettings --results-directory TestRelease`
5. `python tools/coverage_summary.py TestRelease --require-full`
6. `dotnet run --project bench/LendingBench -c Release --no-build`

Код бизнес-логики расположен в `src/Library.Lending`, тесты в `tests/Library.Lending.Tests`. Включённый в CI порог применяется к строкам и ветвям модуля выдачи. Для блокировки слияния в GitHub должна быть назначена обязательная проверка Build and test для ветки main.
