# Документація Seism

Дата початкового перенесення: 2026-11-04. Це робоча документація, яка доповнюється з розвитком проєкту. Вона не є готовим текстом дипломної записки.

## Короткий маршрут читання

- Власнику зараз: [context](context/project-context.md) → [setup](development/setup-windows.md) → [GitHub](development/github-workflow.md).
- Новому помічнику: [handoff](context/handoff.md) → [current-state](context/current-state.md) → [decisions](decisions/decision-log.md).
- Перед реалізацією: відповідні розділи [повного дизайну](design/technical-design-uk.md) + [підтримка без Docker](design/non-docker-support.md) + [backlog](planning/backlog.md).

## Покажчик

| Документ | Для чого |
|---|---|
| [Project context](context/project-context.md) | Що будуємо, навіщо, що підтверджено, універсальність і межі |
| [Discussion history](context/discussion-history.md) | Зміст розмов, уточнення, оцінки та походження рішень |
| [Current state](context/current-state.md) | Фактичний стан, перевірки й наступні кроки |
| [Handoff](context/handoff.md) | Передача в інший чат/інструмент без втрати контексту |
| [Technical design](design/technical-design-uk.md) | Повний 36-розділовий дизайн, schema, adapters, safety, telemetry |
| [Non-Docker support](design/non-docker-support.md) | Docker/Compose і managed local process як окремі profiles |
| [Decision log](decisions/decision-log.md) | Статуси рішень, причини, superseded proposals |
| [Повна дорожня карта](planning/development-roadmap.md) | 19 етапів E00–E18: роботи, навчання, milestones/gates, minimum/optional і наступні п’ять кроків |
| [Короткий календарний огляд](planning/roadmap.md) | Орієнтовний розподіл часу й продовження після диплома |
| [Backlog](planning/backlog.md) | Роботи за пріоритетом і перевірювані acceptance criteria |
| [Collaboration](development/collaboration.md) | Як власник і помічник розробляють та навчаються разом |
| [Windows setup](development/setup-windows.md) | Що є, чого бракує, що встановлювати зараз/пізніше |
| [GitHub workflow](development/github-workflow.md) | Репозиторій, перший commit/push, branches, clone на іншій машині |
| [Documentation maintenance](development/documentation-maintenance.md) | Коли й які файли оновлювати |
| [Academic context](research/academic-context.md) | Тема, опис керівнику, предмети, оцінка і межі новизни |
| [Sources](research/sources.md) | Перевірені раніше офіційні джерела й актуальність |
| [Changelog](CHANGELOG.md) | Історія суттєвих змін документації/проєкту |

## Пріоритет і статус документів

Нова пряма інструкція власника → factual code/tests → актуальний decision-log/current-state → тематичний дизайн → старі discussion notes. Якщо є конфлікт, виправити документи, а не приховати його. Факт реалізації завжди доводиться кодом/запуском; design не доводить реалізацію.

`user-confirmed` — сказано/погоджено власником; `recommended` — запропоновано помічником; `open` — потребує вибору/перевірки; `implemented` — є реалізація; `verified` — є запис конкретної перевірки. Більшість технологічного дизайну поки recommended.

Батьківська папка містить `Seism/`, `Дипломна документація/`, `Методичні матеріали/`. Git repository має бути всередині Seism, щоб особисті документи й матеріали не потрапляли в нього випадково.
