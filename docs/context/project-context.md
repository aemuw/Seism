# Контекст Seism

Оновлено: 2026-11-04. Для початку іншого чату достатньо цього файла, current-state та AGENTS.md; для технічного планування прочитати повний дизайн.

## Продукт

**Seism — Architecture-Aware Polyglot Resilience Testing Platform.** Назву Seism явно обрано власником після обговорення Seism/Temper/Shear/Brink/Strain. ChaosLab — попередня робоча назва. Немає заяви про юридичну унікальність назви.

Платформа повинна: аналізувати структуру системи; формувати unified graph ресурсів і залежностей; виявляти технології; знаходити кандидатні critical dependencies/SPOF; пропонувати релевантні experiments; виконувати їх контрольовано; збирати telemetry; порівнювати expected і observed behavior/blast radius; формувати доказовий звіт.

Первинний користувач — backend developer/tech lead невеликої команди; local development і CI. Продукт має потенціал стартап-продовження, але commercial demand не перевірений. Диплом/курсач повинен залишатися завершуваним одним студентом.

## Вимоги власника, підтверджені розмовою

- Ядро переважно C#/.NET, без прив’язки до C# тестованих застосунків.
- Різні мови/стеки, monolith/modular monolith/microservices, з БД і без неї — цільова область universal model.
- **Docker може бути, але не обов’язковий для тестованого проєкту** — останнє пряме уточнення власника. Підтримка Compose не скасовується.
- Структура має дозволяти звичайні процеси, HTTP/gRPC/WebSocket, SQL/NoSQL, cache, brokers/queues, external APIs, file storage і workers, але це не означає готовий adapter для кожного з першого дня.
- Не обмежувати систему кнопкою container stop. Архітектурний аналіз/рекомендації/вимірювання впливу мають бути суттю роботи.
- Не ускладнювати заради диплома. Обґрунтовувати кожну технологію.
- Працювати з GitHub. Реалізовувати поступово з активною участю власника, поясненнями та оновленням docs.
- Контекст зберігати у repository files для переходів між чатами, моделями й акаунтами.

## Що означає універсальність

Спільна модель + різні adapters дають широку підтримку runtime/protocols. Container stop не залежить від мови; TCP latency залежить від керованого route; OTel потребує instrumentation. Framework/config detection потребує ecosystem rules; глибока семантика коду — спеціалізованих analyzers.

Не обіцяти «будь-який репозиторій автоматично повністю зрозуміємо». Pure static scan не є реальним resilience experiment. Потрібні test runtime, навантаження, observations, дозволений injection mechanism і measurable assertions. Якщо чогось бракує — показати missing capability/unknown/Inconclusive.

Звичайний local process не треба containerize для Seism. Target без Docker і platform dependencies у Docker можуть співіснувати. Повністю container-free deployment самої Seism — окрема майбутня вимога, наразі її не підтверджено.

## Поточна рекомендована архітектура

Modular monolith ASP.NET Core Control Plane; окремий Agent для привілеїв і cleanup; PostgreSQL control storage; SQLite agent journal; React/TypeScript graph UI; SignalR. DockerAdapter та LocalProcessAdapter — два runtime profiles. HTTP/TCP adapters і OTel — незалежні від мови.

PostgreSQL tables + JSONB для graph/evidence, C# in-memory algorithms; Neo4j/ArangoDB не потрібні без доказу bottleneck. Немає Redis/RabbitMQ у backend платформи. OTel Collector + Prometheus + Jaeger — telemetry infrastructure. .NET Aspire optional, не target requirement.

Деталі schema, evidence score, adapters, experiments, safety, queries та faults — у technical-design-uk.md. Для native process profile уточнення — non-docker-support.md; його readiness не доведена spike.

## AI

Optional пояснення report/suggestions/candidate cascade/NL queries на graph facts. AI не встановлює факти, не дозволяє fault, не рахує verdict, не змінює production code. Provider abstraction, no-AI deterministic reports, один optional provider замість п’яти SDK. Free-tier quotas/data policies не гарантувати; local model не означає нульову hardware cost. Redaction/opt-in перед передаванням даних.

## Чому Redis/RabbitMQ згадуються

Це типи **target dependencies** у demo: Redis для cache/fallback/latency, RabbitMQ для async delivery/backlog/recovery. Власному backend-у Seism у поточному дизайні вони не потрібні. Аналізований проєкт не зобов’язаний мати жоден із них або взагалі БД.

## Scope і невизначені рішення

Базовий дипломний план: Compose та мінімальний managed local process; manifests/config detection .NET/Java/Node/Python; HTTP/PG/Redis і RabbitMQ discovery/demo; single faults; graph provenance; rule ranking; measurements; recovery; predicted/observed report; CI CLI.

Roslyn — бажане перше розширення після ядра, не обов’язковий повний semantic analyzer. Kubernetes, Kafka-specific faults, DNS/packet loss і concurrent scenarios можуть додаватися вибірково за часом, не всі стають mandatory. Production execution не є graduation gate. Власник запитував про розширення, але не затвердив необмежений scope.

Найперші spikes мають перевірити identity/OTel/route/restore та керування managed process. Додавання native profile витрачає резерв; scope/roadmap переглянути після evidence, а не оголосити його безкоштовним.

## Доказовість і safety

Configured ≠ observed. Library present ≠ resilience behavior verified. No fallback detected ≠ fallback absent. Unknown ≠ healthy. Error-free window з нулем запитів ≠ Passed. Metric correlation ≠ proved causality.

Експеримент має target/fault/parameters/duration/hypothesis/workload/abort/rollback/result. Fault removal, component health та business recovery — окремі результати. Agent має explicit target allowlist, lease/deadlines, restore journal, independent-of-control-plane watchdog, supported supervisor. Restore не повертає автоматично втрачені дані/side effects.

Універсальна безпека не доведена; bounded guarantees залежать від execution profile і доступності OS/host/runtime. Native profile не успадковує Docker restart guarantee. Production/Unknown environment не дозволяються в дипломному MVP.

## Результат диплома

Working prototype + reproducible demo + labelled ground truth + оцінка discovery accuracy, latency, cleanup reliability, predicted/observed impact і overhead. Формальна тема й опис керівнику — academic-context.md. Оцінка концепції 84/100 була суб’єктивною rubric-based оцінкою, а не оцінкою комісії чи статистичним фактом.
