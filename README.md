# Seism

Architecture-aware resilience testing for polyglot systems.

Seism — дипломний проєкт платформи, яка аналізує архітектуру програмної системи, поєднує конфігураційні й runtime докази у граф залежностей, допомагає обрати релевантні перевірки відмовостійкості, виконує контрольовані ін’єкції та порівнює очікуваний вплив зі спостереженим.

**Статус на 2026-11-04:** перенесено й актуалізовано проєктну документацію. Код, solution і technical spikes ще не створені. Git не ініціалізований; URL GitHub-репозиторію ще не задано. Назву **Seism** обрав власник; доступність торгової марки/домену не перевірена.

## З чого почати

1. [Контекст і зафіксовані домовленості](docs/context/project-context.md).
2. [Підготовка Windows і потрібні програми](docs/development/setup-windows.md).
3. [Створення репозиторію GitHub і перший push](docs/development/github-workflow.md).

Для продовження в іншому чаті: [handoff](docs/context/handoff.md) і [поточний стан](docs/context/current-state.md). Повний покажчик: [docs/README.md](docs/README.md).

## Важливі межі

- Ядро переважно C#/.NET; тестовані системи можуть бути іншими мовами.
- **Docker дозволений, але не обов’язковий для тестованого проєкту.** Потрібні два execution profiles: Docker/Compose та контрольований запуск звичайного процесу. Docker для власної інфраструктури Seism — окреме питання.
- Універсальна модель не означає повний автоматичний аналіз будь-якого коду. Для кожного ecosystem зазначаємо глибину підтримки.
- AI необов’язковий; він пояснює перевірені дані, а не визначає архітектуру, safety чи verdict.
- Redis/RabbitMQ не потрібні backend-у Seism у поточному дизайні. У demo вони представляють різні залежності тестованої системи.
- Production execution не входить до обов’язкового scope; відновлення та доказовість важливіші за ширину fault catalog.

## Рекомендований стек — до перевірки spike

C#/.NET 10 LTS; ASP.NET Core; modular monolith Control Plane + окремий Agent; React/TypeScript/React Flow; PostgreSQL; SQLite journal; OTel Collector + Prometheus + Jaeger; Docker API + Local Process Adapter + HTTP/TCP proxies; SignalR. Обґрунтування й альтернативи — у [повному дизайні](docs/design/technical-design-uk.md).

## Формат роботи

Власник залучений у розробку й навчається на кожному етапі. Помічник дає невеликі завершені порції коду з поясненням, допомагає запускати, перевіряти й розбирати помилки. Поточне завдання не дає дозволу мовчки реалізувати весь проєкт. Правила: [collaboration](docs/development/collaboration.md), [AGENTS.md](AGENTS.md).

Текст диплома та методички зберігаються в сусідніх папках поза цим майбутнім code repository.
