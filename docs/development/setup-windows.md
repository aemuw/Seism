# Підготовка середовища Windows

Snapshot: 2026-11-04, з подальшим уточненням власника про встановлений .NET 10 SDK. Пояснення для початку роботи; не команда встановити все одразу. Якщо крок уже виконаний, повторювати його не потрібно.

## Що потрібно зараз

| Інструмент | Для чого | Фактичний стан | Дія |
|---|---|---|---|
| Git | Локальна історія змін і зв’язок із GitHub | 2.51.0.windows.2 | Уже є |
| GitHub account | Remote repository | aemuw/Seism; origin налаштовано | Початкове налаштування вже виконано; visibility за вибором власника |
| .NET 10 **SDK** | Компіляція/запуск C# backend, Agent, tests | Власник надав вивід про SDK 10.0.403 поруч із 9.0.306 | Уже встановлено; видаляти 9 не потрібно |
| VS Code | Редагування, terminal, debugger | Executable є | Можна використати наявний |
| C# tooling | Navigation/debug/test у VS Code | Extensions не перевірено | Перевірити/додати C# Dev Kit за потреби |
| Node.js + npm | Build frontend React/TypeScript | Node 24.21.0, npm 11.19.0 | Зараз перевстановлення не потрібне; version compatibility перевірити при frontend scaffold |

SDK — набір для розробки: compiler, CLI, templates, build tools і runtimes. Встановлення лише runtime не достатнє для `dotnet build`.

.NET 10 обрано як LTS. Для нового проєкту не починати на .NET 9 лише тому, що він уже встановлений. Exact supported patch оновлюється на момент installation. [Офіційний download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), [support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).

VS Code достатній; немає необхідності одразу ставити Visual Studio і Rider. Якщо власник віддасть перевагу іншій IDE, stack не змінюється. [VS Code .NET setup](https://code.visualstudio.com/docs/languages/dotnet). Node 24 — LTS у перевіреному release list; це runtime інструментів UI, а не заміна C# backend. [Node releases](https://nodejs.org/en/about/previous-releases).

## Як перевірити після installation

У новому PowerShell terminal:

```powershell
git --version
dotnet --list-sdks
dotnet --version
node --version
npm.cmd --version
```

Очікуємо рядок `10.0.xxx` у списку SDK. `dotnet --version` у цьому repo після pin має показувати вибраний SDK; `global.json` створимо разом із першим solution, після перевірки встановленої версії. Зараз такого файла немає. `npm.cmd` обходить можливий PowerShell execution-policy block для npm.ps1 без зміни глобальної policy.

## Що потрібне на наступних етапах

- **Docker Desktop/WSL2:** зручний запуск PostgreSQL, Collector, Prometheus, Jaeger, proxies і контейнерного demo. CLI 29.2.1/Compose v5.1.0 знайдено; daemon readiness не перевірено. Потреби в перевстановленні наразі не доведено. [Windows guide](https://docs.docker.com/desktop/setup/install/windows-install/).
- **PostgreSQL 18:** storage Seism. Спочатку можна запускати container, не обов’язково ставити system service.
- **OTel Collector, Prometheus, Jaeger, Toxiproxy:** runtime dependencies spike; бажано pinned images/binaries. Не встановлювати вручну п’ять продуктів до готового minimal run profile.
- **Java/Python:** для native demo відповідними мовами; versions визначити за demo compatibility. У контейнерному demo runtimes можуть бути в images.
- **Database GUI:** optional, коли почнемо schema/migrations. Жоден конкретний GUI не є вимогою.
- **GitHub CLI:** optional; відсутність `gh` не заважає Git/GitHub workflow.

Docker credentials/config не треба копіювати в repo або чат. Якщо у власному terminal команда `docker info` працює, warning у середовищі помічника сам по собі не є приводом міняти permissions.

## Стек по ролях

| Роль | Рекомендація |
|---|---|
| Core/backend | C#, .NET 10, ASP.NET Core |
| Architecture | Modular monolith + separate Agent; profiles Docker і managed native process |
| UI | React, TypeScript, React Flow; рішення рекомендоване, не user-locked навіки |
| DB | PostgreSQL, EF Core/Npgsql compatible versions |
| Journal | SQLite у persistent local state агента |
| Real-time | SignalR |
| Telemetry | OpenTelemetry, Collector, Prometheus, Jaeger |
| Faults | Docker API / LocalProcessAdapter / TCP proxy / HTTP fault proxy |
| Tests | xUnit, meaningful integration/recovery tests, Testcontainers для container profile |
| AI | Optional provider abstraction після deterministic core |
| GitHub | Один code repo Seism, small commits/tasks |

Redis і RabbitMQ для backend Seism не встановлювати. Aspire, Kubernetes, Kafka, cloud accounts і paid AI subscriptions зараз не потрібні.

## Важливе про Docker

Наявність Docker для **нашої лабораторії** не означає вимогу Docker до **target project**. Для target без Docker Agent запускається на потрібному host і керує лише дозволеними процесами; не намагатися дістатися Windows process із Linux Agent container. Native supervisor/cleanup контракт перевіряється окремим spike.
