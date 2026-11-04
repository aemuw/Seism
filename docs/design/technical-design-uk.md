# Seism: технічне проєктування Architecture-Aware Polyglot Resilience Testing Platform

Версія: 1.1. Дата: 4 листопада 2026 року. Статус: рекомендований дизайн для дипломного прототипу; реалізація ще не виконана.

Оновлення після початкової специфікації: власник обрав **Seism** замість робочої назви ChaosLab. **Docker може бути, але не є обов’язковим для тестованого проєкту**: Compose profile зберігається, до дипломного плану додається мінімальний managed Local Process profile. Docker для інфраструктури Seism — незалежний вибір. Повний контракт native profile і ще відкриті supervisor/OS питання — у [non-docker-support.md](non-docker-support.md). Контекст/статуси — [project-context](../context/project-context.md), [decision log](../decisions/decision-log.md), актуальний навчальний workflow — [collaboration](../development/collaboration.md). Усі product capabilities поки planned, не implemented/verified.

Документ продовжує наданий контекст попередньої розмови: ядро на C#/.NET, аналізовані системи — гетерогенні, наявність БД не є обов’язковою. Ідея детектора шахрайських сайтів до цього проєкту не входить. Продуктові рішення нижче — рекомендації автора проєктування, а не вже погоджені користувачем обмеження.

## 1. Висновок і критична оцінка концепції

**Тема сильна для диплома за умови вузького експериментального ядра. Стартапова цінність поки є гіпотезою.** Найважча частина — встановити, яка залежність справді використовується, як її правильно ідентифікувати та чи пов’язане погіршення метрик із відмовою. Саме ін’єкцію latency вже вміють готові інструменти.

Реальна проблема: розробник бачить, що API працює у звичайних умовах, але часто не має повторюваного способу перевірити timeout, деградацію необов’язкової залежності, retry amplification, втрату повідомлень та відновлення після збою. Налаштування окремо topology map, proxy, навантаження, telemetry і критеріїв успіху потребує роботи.

Проте «polyglot» не є самостійною новизною: мережеві та контейнерні ін’єкції зазвичай не залежать від мови. «Architecture-aware» також не є вільною нішею. Gremlin уже має автоматичне виявлення залежностей та reliability tests. Azure Chaos Studio описує discovery ресурсів і рекомендації сценаріїв у Workspaces, що наразі позначено preview. [Gremlin dependencies](https://www.gremlin.com/docs/reliability-management-dependencies), [Gremlin RM](https://www.gremlin.com/docs/reliability-management-overview), [Azure overview](https://learn.microsoft.com/en-us/azure/chaos-studio/chaos-studio-overview).

**Робоче позиціонування:** локальна лабораторія перевірки відмовостійкості для backend-команд, яка працює з Docker Compose і керованими звичайними процесами: імпорт конфігурації → підтвердження topology через telemetry → пояснений вибір експерименту → безпечне виконання → перевірюваний звіт. Початкова продуктова гіпотеза була Compose-first; native profile додано за уточненням власника, його setup cost ще треба виміряти.

Сильна сторона цього поєднання — низький поріг початку без Kubernetes і cloud account, походження кожного архітектурного твердження та порівняння очікуваного і спостереженого впливу. Водночас Dev Proxy і Toxiproxy вже дають простий локальний початок. Перемогти їх можна лише якістю всього workflow, а не кількістю fault types. [Dev Proxy](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/overview), [Toxiproxy](https://github.com/Shopify/toxiproxy/blob/main/README.md).

Не можна обіцяти «будь-який проєкт без налаштувань». Правильна обіцянка: **спільна модель для різних систем, із явно вказаними рівнями підтримки та невідомими ділянками**. Без instrumentation, workload і доступу до середовища платформа знає менше; вона повинна показувати це.

## 2. Користувачі, проблема та продуктові гіпотези

Первинний користувач — backend developer або tech lead команди 2–20 розробників, що запускає кілька сервісів локально чи у CI. DevOps допомагає налаштувати середовище. SRE великої компанії — майбутній користувач, але не початковий покупець. Студент і викладач — хороші користувачі демонстраційної лабораторії, проте не доказ комерційного попиту.

| Сценарій | Перевірювана гіпотеза | Що потрібно спостерігати |
|---|---|---|
| PostgreSQL не відповідає | API завершує запити в межах timeout, не накопичує необмежену чергу | бізнес-результат, latency, active requests, pool metrics за наявності |
| Redis додає 2 секунди | Checkout використовує fallback і зберігає ≥95% успішних операцій | fallback metric, checkout assertions, retries, P95 |
| Payment API повертає 500 | Немає подвійного списання; помилка контрольована | idempotency assertion, стан замовлення, trace |
| RabbitMQ недоступний | HTTP-запит поводиться відповідно до outbox/fail-fast контракту | delivery assertions, outbox/backlog, час відновлення |
| Сервіс Orders зупинено | Gateway швидко деградує, інші маршрути живі | метрики по маршрутах, timeout, circuit breaker |
| Packet loss | TCP retransmission не спричиняє лавину retries | latency, throughput, retries; Linux network tooling |
| DNS failure | Нові resolution failures обробляються в межах budget | DNS TTL/cache, час нового з’єднання, resolver failures |

Потрібно розрізняти «HTTP 200» та успішну бізнес-операцію. Payment fallback, який повертає 200 без створення коректного замовлення, не вважається успіхом.

Перед стартап-продовженням: 8–12 інтерв’ю backend-команд, 5 пілотів на їхніх Compose-проєктах. Перевіряти час до першого корисного експерименту, години ручного налаштування, знайдені дефекти й повторне використання через 2–4 тижні. Орієнтир: ≥3 з 5 пілотів повторно запускають сценарії без допомоги автора. Це запропонований критерій перевірки попиту, а не результат дослідження ринку. Якщо потрібен лише одноразовий timeout-test, існуючий proxy виграє за простотою.

## 3. Назва та клас системи

Обрана власником назва — **Seism**. ChaosLab — історична робоча назва. Унікальність назви, торгові марки й домен тут не перевірялися.

Клас: **Architecture-Aware Resilience Testing Platform**. Короткий опис: **Developer Resilience Lab for Polyglot Systems**.

| Формулювання | Оцінка |
|---|---|
| Chaos Testing Platform | Зрозуміло, але звужує увагу до ін’єкцій |
| Resilience Testing Platform | Найточніше: включає гіпотези, telemetry і відновлення |
| Architecture-Aware Chaos Engineering Platform | Технічно коректно, довго для назви продукту |
| Polyglot Reliability Testing Platform | «Reliability» ширше за реально перевірюваний набір властивостей |
| Developer Resilience Lab | Хороше позиціонування локального продукту |
| Failure Testing Platform | Занадто загальне |

У дипломі варто використовувати повну описову назву, у UI — Seism.

## 4. Архітектура платформи й альтернативи

Рекомендація: **modular monolith Control Plane + окремий Chaos Agent + готові telemetry backends і fault proxies**. Це два власні executable-компоненти; логічні модулі не стають окремими сервісами.

Розглянуті альтернативи:

1. CLI-only поверх Toxiproxy: найшвидше, але недостатньо для дослідження topology/evidence і графічного звіту. CLI залишається тонким клієнтом API.
2. Modular monolith + agent: достатня ізоляція привілеїв і помірна операційна складність. Рекомендований варіант.
3. Discovery, Runner, Analyzer як microservices: додає distributed state, contracts, deployment і діагностику збоїв самої платформи. Для одного студента невиправдано.

```text
Browser UI / CLI
       │ REST + SignalR
       ▼
ASP.NET Core Control Plane
 ├─ Projects / Environments / Access
 ├─ Discovery + Identity Resolution
 ├─ Architecture Graph + Risk Analysis
 ├─ Experiment Catalog + Recommendations
 ├─ Experiment Coordinator + Safety Policy
 ├─ Telemetry Queries + Result Analysis
 └─ Reports + optional AI Explanation
       │                   │
       │ PostgreSQL        ├── Prometheus / Jaeger query APIs
       │                   │
       └── outbound agent command stream ◄── Chaos Agent
                                             ├─ Docker API
                                             ├─ Managed Local Process API (native Agent profile)
                                             ├─ Toxiproxy API
                                             ├─ HTTP fault proxy API
                                             └─ local journal + rollback watchdog

Target apps ── OTLP ── OTel Collector ── Prometheus / Jaeger
Traffic harness ──► target business flows
```

Стрілка команд означає логічний напрям Control Plane → Agent; мережеве з’єднання ініціює агент. Control Plane і його PostgreSQL, Collector, agent та fault proxies ніколи не є chaos targets у MVP.

Основні deployment boundaries: браузер; Control Plane; агент із дозволеним доступом до target runtime (Docker або native process host); тестована система; сховище telemetry. Відмова тестованої системи не повинна заблокувати cleanup/control traffic.

## 5. Unified Architecture Model

**Не змішувати логічний сервіс, його контейнер і репліки в один вузол.** Граф є типізованим directed multigraph із шарами та provenance.

Шари:

- Logical: Application, Service, Gateway, Worker, ScheduledTask, Database, Cache, MessageBroker, Queue/Topic, ExternalApi, FileStorage, DnsResolver, Module.
- Deployment: Host, Process, Container, Pod, DeploymentGroup, Volume, Network.
- Execution: BusinessFlow, Endpoint/Operation — деталізований шар лише для підтримуваних сценаріїв.

Service може мати роль Gateway або Worker; Database має technology PostgreSQL і розгортається в Container. Не створювати дублікати через взаємовиключний enum «Service чи Gateway». Resource містить `kind`, `roles[]`, `technologyFacts[]`.

Зв’язки: `calls`, `reads`, `writes`, `publishes`, `consumes`, `depends_on`, `connects_to`, `exposes`, `authenticates_through`; структурні `contains`, `runs_in`, `instance_of`, `backed_by`. Queue живе в broker через `contains`; consumer залежить від queue через `consumes`.

Напрям залежності: `Orders → Redis` означає, що Orders використовує Redis. Вплив відмови поширюється переважно **проти** цього напряму. Для async, resource contention і заповнення backlog потрібні окремі правила, а не сліпий reverse traversal усіх ребер.

Мінімальні атрибути Resource: stable key, environment, logical identity, deployment identity, aliases, endpoint references, roles, detected technologies, lifecycle, observation coverage. Container ID — deployment identity, не stable ID логічного сервісу.

Dependency містить source/target, relation, protocol, operation scope, sync/async, optional/required/unknown, criticality, timeout/retry/fallback facts, evidence references, first/last seen, valid interval. TCP connection не доводить `writes`; точніша семантика з’являється лише за відповідного доказу.

Identity resolution: Compose project + service name → logical identity; container labels → deployment; OTel `service.namespace`, `service.name`, environment і `service.instance.id` → telemetry. DNS aliases, URL host, порт і configured mappings — допоміжні ключі. NAT/proxy endpoints нормалізуються окремою routing map. Не зливати два сервіси лише через однаковий IP чи порт. Нерозв’язаний endpoint лишається External/Unknown resource із поясненням.

Snapshots immutable: source revision, Compose/config hashes, environment, collected_at, time window, discovery versions. Після нового scan створюється новий snapshot. Manual overrides живуть окремо з автором, причиною й терміном дії, щоб не стирати evidence.

## 6. Зберігання графа

| Варіант | Перевага | Вартість/обмеження | Висновок |
|---|---|---|---|
| PostgreSQL: Resource + Dependency + JSONB | Один storage для graph, runs, users; transactions; індекси | Складні graph queries менш зручні | **MVP** |
| PostgreSQL recursive CTE | Reachability, bounded traversal без нового продукту | Потрібні cycle/depth limits | Використовувати вибірково |
| In-memory adjacency lists у C# | Прості BFS, SCC, ranking; швидко на малих графах | Не durable storage | Алгоритмічна проєкція snapshot |
| Neo4j | Cypher, graph-centric queries | Друге сховище, sync і адміністрування | Лише за доведеної потреби v2+ |
| ArangoDB | Document + graph під одним API | Новий стек і зайва міграційна/операційна робота | Не обирати для MVP |

PostgreSQL recursive queries підтримують обходи та обробку циклів; для сотень ресурсів і тисяч ребер рекомендую завантажувати snapshot у пам’ять і виконувати алгоритми там. Це design target, не виміряна продуктивність. [PostgreSQL WITH](https://www.postgresql.org/docs/current/queries-with.html).

## 7. Discovery Engine: рівні та межі

Discovery — набір незалежних collectors → normalized facts → identity resolution → evidence fusion → graph snapshot. Кожен collector повертає також warnings, coverage і unresolved references. Відсутність знайденого зв’язку не дорівнює його відсутності.

| Рівень | Джерела | Що реально встановлює | MVP |
|---|---|---|---|
| D0: manual contract | `seism.yaml`, launch profiles, aliases, business flows | Намір користувача, criticality, дозволені targets | Так |
| D1: manifests/config | Compose, Dockerfile, package manifests, env/config | Deployment topology, technology hints, configured endpoints | Так |
| D2: runtime inventory | Docker inspect/events або managed process receipts, ports, health | Реальні екземпляри, running state, ownership | Docker і мінімальний Local Process profile |
| D3: observed interactions | OTel client/server spans, messaging links, metrics | Виклики, які відбулися у вікні спостереження | HTTP + підтримувані DB/cache spans |
| D4: source patterns | AST і framework-specific rules | Потенційні залежності й resilience configuration | Вузький C# analyzer після ядра |
| D5: advanced runtime | eBPF, sockets, resolver visibility | Неінструментовані зв’язки | Після диплома |

Compose `depends_on` — порядок/умова запуску, а не доказ бізнес-виклику. Спільна Docker network означає можливість зв’язку. Dockerfile показує спосіб запуску й базовий образ, але не повний call graph. DNS/network membership не замінює telemetry. [Compose networking](https://docs.docker.com/compose/how-tos/networking/).

MVP читає original YAML і, за необхідності, normalised `docker compose config --format json` з контрольованими arguments, без `up`, `build` або виконання коду репозиторію. Значення secrets відкидаються до збереження результату. `.env` використовується лише за явного local configuration scope, не виводиться в лог.

Kubernetes YAML: майбутній reader workloads, services, selectors, ConfigMaps і references; NetworkPolicy — дозволена connectivity, не observed flow. Helm: імпорт уже відрендерених manifests; автоматичні plugins/hooks і виконання довільного chart не потрібні.

Aspire: майбутній adapter імпортує підтримуваний resource-model export/API або підготовлений manifest; не покладатися на вічно стабільний формат AppHost. AppHost — C# програма, повне розуміння її ресурсів простим AST неможливе. Не запускати невідомий AppHost під час scan. Aspire вже орієнтується на polyglot applications, тому це окреме джерело топології, а не вимога до користувача. [Aspire polyglot](https://aspire.dev/hub/glossary/polyglot/).

Managed processes, які запускає Agent за explicit manifest, додано до дипломного плану. Довільні вже запущені processes, host-wide open ports/socket scanning і unrestricted attach/mutation — v1/v2. Docker inventory не замінює native process identity; деталі в non-docker-support.md.

## 8. Source analysis: порівняння та рішення

| Інструмент | Що дає | Чого не гарантує | Рішення |
|---|---|---|---|
| Roslyn | C# syntax, symbols, semantic model | Динамічний DI/config/runtime composition | Optional syntax rules після ядра; semantic mode пізніше |
| Tree-sitter | AST багатьох мов, швидкі query rules | Type resolution і межпроцедурний аналіз | Пілот для 1–2 мов у v1 |
| TypeScript Compiler API | AST/type checker JS/TS ecosystem | Runtime env, dynamic modules | TS adapter у v1; pin supported compiler API |
| JavaParser + Symbol Solver | Java AST і symbol resolution | Spring runtime wiring без додаткових правил | v1/v2 |
| Python `ast` | Структура коду й literals без execution | Dynamic imports, monkey patches, runtime DI | Вузькі Python rules у v1 |
| Pyright | Type analysis Python | Реальна runtime topology | Не потрібен у MVP |
| Go `go/parser`, `go/ast`, `go/types` | Syntax/type analysis Go | Runtime addresses/config | Go helper у v2 |
| rust-analyzer | Семантичний Rust tooling | Простіша інтеграція; runtime graph | Надмірно для MVP |
| «Універсальний parser» | Єдина форма доступу до синтаксису | Єдина семантика framework-ів | Не вважати універсальним analyzer |

Roslyn і Tree-sitter розв’язують різні рівні задачі; AST не є готовим dependency graph. [Roslyn model](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/compiler-api-model), [Tree-sitter](https://tree-sitter.github.io/tree-sitter/), [TS Compiler API](https://github.com/microsoft/TypeScript/wiki/Using-the-Compiler-API), [JavaParser](https://javaparser.org/getting-started.html).

**Обов’язковий дипломний мінімум:** чотири ecosystem manifest readers, framework/config signatures, Compose/Docker discovery і explicit managed-process launch discovery, OTel. **Optional після ядра:** 3–5 C# syntax rules: registration HTTP client, Redis connection reference, PostgreSQL connection reference, timeout/retry configuration. Вони показують extension mechanism без обіцянки повного C# аналізу; їх відсутність не блокує готовність MVP. Матриця підтримки Roslyn означає цей optional рівень, а не обов’язковий semantic analyzer.

Не запускати MSBuild targets, Maven, npm scripts чи Python imports для аналізу недовіреного репозиторію. Semantic mode, який потребує build environment, — explicit sandboxed feature пізніше. Аналізатор має file/size/time limits, не переходить symlink за repository root.

## 9. Підтримка мов і технологій

Підтримка розділяється на чотири незалежні колонки: detection, dependency discovery, fault execution, semantic analysis. Контейнер із Rust можна зупинити без Rust analyzer.

| Ecosystem | Detection MVP | Configuration/manifest MVP | Runtime MVP | Глибокий source analysis |
|---|---|---|---|---|
| C# / ASP.NET Core | `.csproj`, package refs | appsettings, endpoint refs | OTel SDK | Вузькі Roslyn rules — optional після ядра |
| Java / Spring Boot | `pom.xml`, `build.gradle` signatures | application YAML/properties | OTel Java agent/SDK у demo | Після MVP |
| Node / Express / NestJS | package.json/lock | env/config conventions | Підтримуване OTel instrumentation | Після MVP |
| Python / FastAPI / Django / Flask | pyproject/requirements | env і підтримувані literals | Підтримуване OTel instrumentation | Після MVP |
| Go | go.mod у v1 | manual contract/config | OTel за підготовки користувачем | v2 |
| Rust | Cargo manifests у v1 | manual contract/config | OTel за підготовки користувачем | v2/v3 |
| PHP | composer manifest у v1 | manual contract/config | Наявність instrumentation перевіряється | v2/v3 |

MVP не гарантує всі instrumentation libraries для всіх версій чотирьох мов. Публікується тестована compatibility matrix: runtime, framework, SDK/agent, image digest і підтримувані span attributes.

Technology facts: `technologyId`, version/range/unknown, evidence, detection rule version, confidence category. Rules використовують package IDs, image metadata, config keys, OTel attributes, а не лише port heuristics.

Приклади сигнатур: ASP.NET Core package/framework reference; Spring Boot plugin/starters; Django/FastAPI/Flask у Python dependencies; NestJS/Express у package.json; Npgsql/JDBC driver/psycopg → PostgreSQL candidate; StackExchange.Redis/redis client → Redis candidate; RabbitMQ client і AMQP endpoint; Kafka client і bootstrap servers; Celery/BullMQ → worker/queue semantics candidate.

Polly/Resilience4j package означає `library_present`; знайдена registration — `configured`; telemetry state transition або цільовий тест — `observed`. Не робити висновок «retry/circuit breaker відсутній», якщо його не знайдено.

SQL/NoSQL, файлові системи, WebSocket, gRPC, scheduled/background workers мають місце в universal model. У MVP підтримувані actions обмежуються runtime/protocol capabilities. Frontend бачиться як окремий ресурс; server-side traces не розкривають усі browser calls. Monolith підтримується як один сервіс; modular monolith не розкладається автоматично на модулі без annotations/source rules.

## 10. Confidence Model і provenance

Потрібні два окремі питання: «зв’язок можливий/сконфігурований?» і «зв’язок спостерігався?». Не складати їх в одну псевдоймовірність.

Кожен Evidence: producer, source family, locator (file:line або trace query), environment, revision, observed window, rule, support/contradiction, quality, correlation key. Source families: configuration/source, deployment, runtime interaction, manual assertion. Source і env з одного origin не є двома незалежними доказами.

MVP дає пояснюваний **evidence score**, а не статистично відкалібровану ймовірність:

```text
base = max(weight(evidence_i) × quality_i × freshness_i)
score = clamp(base + min(0.15, 0.05 × extra_independent_families)
              - contradiction_penalty, 0, 1)
```

Початкові ваги для налаштування на benchmark: package-only hint 0.20; source literal/config endpoint 0.55; resolved deployment/config mapping 0.65; matched runtime client/server interaction 0.90. `depends_on` отримує вагу лише для declared startup relation, а не для `calls`. Manual facts мають label `asserted`, а не «100% observed».

Freshness прив’язана до revision/deployment для static facts і TTL observation window для runtime facts; не застосовувати однаковий exponential decay до всього. Одне повторене trace не піднімає score нескінченно. Суперечливі endpoints не зливаються до автоматично «підтвердженої» залежності.

UI categories: Suggested, Configured, Observed, User-asserted, Conflicting, Stale. Окремо: coverage і observation count. Runtime absence — `not_observed_in_window`, а не negative evidence, якщо workload не покрив маршрут.

Приклад Orders → Redis: package знайдено → candidate; REDIS_URL розв’язано в Compose → configured; runtime spans підтверджено → observed. Score і повний evidence list зберігаються разом. Якщо потрібна ймовірнісна інтерпретація у v2, калібрувати на розміченому dataset і перевіряти Brier score/calibration; не називати поточні ваги Bayesian inference.

## 11. Adapter architecture

Один adapter з detect/inject/observe швидко стане надто великим. Розділити ролі, залишивши можливість одному plugin реалізувати кілька interfaces:

```csharp
interface IDiscoveryProvider {
    Task<DiscoveryBatch> DiscoverAsync(DiscoveryContext context, CancellationToken ct);
}
interface ICapabilityProvider {
    Task<CapabilitySet> DescribeAsync(TargetContext target, CancellationToken ct);
}
interface IExperimentTemplateProvider {
    IEnumerable<ExperimentTemplate> Suggest(ArchitectureContext context);
}
interface IFaultAdapter {
    Task<PreparedFault> PrepareAsync(FaultPlan plan, CancellationToken ct);
    Task<AppliedFault> ApplyAsync(PreparedFault prepared, CancellationToken ct);
    Task<RestoreOutcome> RestoreAsync(FaultHandle handle, CancellationToken cleanupCt);
    Task<VerificationOutcome> VerifyRestoredAsync(FaultHandle handle, CancellationToken ct);
}
interface IObservationProvider {
    Task<ObservationBatch> QueryAsync(ObservationQuery query, CancellationToken ct);
}
```

Це контракт дизайну, не готовий SDK. `Prepare` перевіряє preconditions і формує restore intent без ін’єкції; agent durable journal записує intent **до** `Apply`. Handle містить run/action IDs, adapter version, target resolved IDs, lease/fencing token, owned artifact IDs і достатні дані відновлення. Якщо Apply частково спрацював без відповіді, recovery шукає artifacts за action ID і журналом.

Capabilities включають fault IDs, JSON schemas параметрів, supported target types, OS/backend, permission requirements, reversibility, effect scope node/edge, availability і причину unavailable. Наприклад Redis latency доступна лише якщо конкретний consumer route проходить через керований proxy.

| Adapter | Відповідальність | Етап |
|---|---|---|
| DockerAdapter | Inventory, stop/start/restart allowlisted containers | MVP |
| TcpProxyAdapter | Toxiproxy route latency/reset/timeout | MVP |
| HttpAdapter | HTTP fault route, probes, HTTP assertions | MVP |
| PostgreSqlAdapter | Templates/probes; делегує outage Docker/proxy | MVP мінімум |
| RedisAdapter | Templates/probes; делегує outage/latency | MVP мінімум |
| RabbitMqAdapter | Discovery + broker/consumer hypotheses | MVP мінімум; broker stop через Docker |
| LocalProcessAdapter | Start/stop/restart лише власних session processes; OS-specific ownership | Мінімальний дипломний profile; spike required |
| GrpcAdapter | Protocol status injection і probes | v1/v2 |
| KubernetesAdapter | Resource selectors, scoped K8s actions | v2 |
| KafkaAdapter | Broker/partition-aware templates і observations | v2/v3 |
| AspireAdapter | Resource discovery/integration | v1 |

Technology-aware template не обов’язково потребує technology-specific injector. PostgreSQL outage може бути реалізований generic TCP route failure; його гіпотези, target validation і observations при цьому PostgreSQL-aware.

Extension API: versioned manifest, supported contract versions, capabilities schema, required permissions, JSON-RPC/stdio або gRPC process boundary. Для MVP лише trusted built-in assemblies через DI; ніяких runtime downloads або marketplace. `AssemblyLoadContext` не є security sandbox. Сторонні plugins пізніше запускаються окремо з обмеженим brokered API; plugin не отримує raw Docker socket. Lifecycle contract tests: prepare, partial apply, repeated restore, cancellation, agent restart, version compatibility.

## 12. Каталог відмов та механізми

Зберігати fault definition окремо від adapter implementation; capability status визначається для конкретного середовища.

| Група | Faults | Механізм/важливе обмеження | MVP |
|---|---|---|---|
| Process/container | stop, restart, kill | stop із grace period відрізняється від crash/kill | stop + start |
| Resource pressure | CPU, memory, disk | bounded stress у target cgroup/volume; OOM/data risks | Ні |
| Network | latency, jitter, timeout/blackhole, reset, bandwidth | TCP proxy для конкретного route | latency + unavailable |
| Packet loss/partition | kernel-level loss, isolation | Linux netem/network namespace; не універсально на host OS | Ні |
| DNS | NXDOMAIN/SERVFAIL/timeout | Scoped resolver; TTL/cache і нові з’єднання | Ні |
| HTTP | 500/429, slow response, timeout, malformed body | Programmable reverse proxy/stub, TLS constraints | 500/429 + timeout |
| PostgreSQL | outage/restart/latency/partition | Docker/proxy; scope всі клієнти чи один route | outage + latency |
| PostgreSQL semantic | locks, pool exhaustion, read-only | SQL helper/session ownership; pool належить клієнту | Ні |
| Redis | outage, latency, eviction, miss storm | Outage/proxy; eviction/miss semantics потребують isolated dataset | outage + latency |
| RabbitMQ | broker/consumer outage, backlog, network interruption | Docker/proxy; backlog — workload/consumer scenario | broker stop через generic adapter |
| Kafka | broker loss, slow consumer, lag, partition unavailability | Topology/replication/leader-aware actions | Ні |
| gRPC | UNAVAILABLE, DEADLINE_EXCEEDED, RESOURCE_EXHAUSTED | gRPC-aware proxy/interceptor; HTTP 500 не еквівалент | Ні |
| File storage | unavailable/read-only/latency/disk-full | Isolated mount/helper; never host root filesystem | Ні |
| Workers/queues | paused consumer, retry storm, poison message | Scenario + controlled payloads/probes | Ні |
| WebSocket | disconnect, slow frames, missed heartbeat | Stateful protocol-aware proxy | Ні |

Toxiproxy працює на TCP-рівні і потребує маршрутизації клієнта через proxy. Latency має напрям stream і не дорівнює автоматично end-to-end request delay. Не називати TCP chunk dropping точним kernel packet loss. Набір toxics залежить від pinned release. [Toxiproxy documentation](https://github.com/Shopify/toxiproxy/blob/main/README.md).

HTTP errors не реалізуються довільною заміною байтів TCP. MVP HTTP fault proxy — невеликий керований ASP.NET Core/YARP route handler із deterministic rule для target host/path і pass-through у звичайному режимі. Для HTTPS: у demo керований HTTP сегмент або явна TLS termination із тестовим cert; ніякого глобального MITM/browser certificate installation. Сторонні Payment API тестуються через local stub, без навантаження на реальний платіжний сервіс.

Route provisioning — явна частина import: `seism.yaml` задає consumer service, upstream dependency, protocol, endpoint config key та proxy listen endpoint. Для container profile платформа генерує окремий Compose override для review; для native profile endpoint передається через схвалені launch settings. Не переписує source/base Compose і не обіцяє автоматично визначити довільний спосіб конфігурації. Test deployment запускається з обраним routing profile, з’єднання перестворюються до baseline. Route readiness доводиться proxy traffic counters + успішним probe/flow; якщо є bypass/pooled direct connection, injection unavailable. Demo постачається з готовим profile. Fault повного вузла через Docker/process stop відрізняється від edge fault через окремий consumer proxy route.

Pool exhaustion — насамперед перевірка client connection pool під load; `max_connections` DB не є тим самим. Kafka «partition failure» — семантичний сценарій із leader/replication, а не stop випадкового broker. Redis eviction і cache flushing можуть бути невідновними для попереднього cache state; у дипломний safe catalog не включати.

## 13. Safety: правила й відновлення

Environment detection — лише підказка. Відсутність слова `prod` нічого не гарантує. MVP policy: **тільки явний Dev/Test environment і target allowlist; окремий Docker context для container profile або owned launch session для native profile; Production і Unknown блокуються без UI override**.

До запуску потрібні: актуальний snapshot, точні container/process-instance/route IDs, capability preflight, активний agent, стабільний baseline, працюючі abort observations, дозволи, верхня межа тривалості й підготовлений restore plan. Container targets мають Compose project label + Seism opt-in label; ім’я контейнера саме по собі недостатнє. Native target має launch receipt із PID/creation-time/session ownership. Targets Control Plane/storage/agent/collector/proxy infrastructure заборонені.

Початкові policy limits: 1 active experiment per environment; 1 mutating target/action одночасно; fault ≤120 s, повний run ≤10 min; parameter limits; scoped routes; заборона volume deletion, host kill, root filesystem stress і arbitrary commands. Це налаштовувані обмеження лабораторії.

Агент має watchdog, незалежний від Control Plane, і durable journal. Watchdog — background task **всередині Agent process**, а не третій executable; він не переживає загибель цього процесу. У container-agent profile supervisor — Docker `restart: always`, journal у persistent named volume, startup cleanup до приймання нових команд. Для native Windows Agent потрібен native supervisor; кандидат Windows Service із recovery policy, вибір перевіряється spike. Linux Agent container не керує Windows host process. Прямий запуск Agent у terminal не має повної crash-recovery acceptance guarantee. Обидва profiles описано в non-docker-support.md.

Heartbeat кожні 2 s; command lease 10 s, коротке renewal лише поки Control Plane живий **і abort observation channel healthy**; жорсткий локальний fault deadline не можна продовжувати понад policy. Втрата lease/control connection → stop new actions + restore owned effects. Watchdog користується monotonic timer; absolute expiry потрібен для recovery після restart. За доступного runtime/proxy target cleanup budget для живого агента — lease expiry + 5 s (ціль ≤15 s); для container Agent crash із успішним Docker supervisor restart — ціль ≤30 s. Native supervisor budget визначається й вимірюється окремо. Це acceptance budgets, не вже отримані гарантії; time-to-business-recovery оцінюється окремо.

Одна лише `try/finally` недостатня. До mutation записати restore intent, а потім effect receipts. На startup агент піднімає journal, перевіряє ownership і усуває orphaned effects. Restore має власний deadline/cancellation token, не token уже скасованого експерименту. Повторення restore — idempotent, лише для власних artifacts. Не використовувати глобальний Toxiproxy reset: він може знести чужі налаштування.

Для mutating run MVP вимагає **виключного операційного керування allowlisted targets**: користувач не виконує паралельні stop/start/redeploy, autoscaler/інший chaos controller не керує ними. Environment lease координує Seism, але не може заборонити Docker administrator. Docker events/inspect виявляють видиму зміну ID, recreate, restart чи configuration; вони не доводять відсутності наміру користувача ще раз stop уже зупинений container.

Stop container відновлює лише exact container ID, який перед ін’єкцією був running і має відповідний action receipt; unexpected lifecycle change → conflict/ManualInterventionRequired. За явного exclusive-control припущення цей receipt є operational ownership. Система не обіцяє відрізнити невидиму повторну ручну stop-команду. Target restart policy й existing connections перевіряються в preflight; у supported demo targets не мають зовнішнього auto-reconciler.

Розділити три факти: `fault_removed`, `target_healthy`, `business_recovered`. Старт контейнера не гарантує відновлення даних/бізнес-операцій. Не обіцяти rollback втраченої інформації, дубльованих платежів чи зовнішніх side effects.

Якщо agent process аварійно завершується, supervisor повинен перезапустити його і journal cleanup. Навмисна зупинка agent container адміністратором, вимкнений restart policy, втрачений journal volume, недоступний Docker daemon/host не входять до bounded recovery guarantee; показати `RecoveryPending/ManualInterventionRequired` і manual cleanup procedure за action receipts. Proxy timeout lease поза agent потрібен у майбутньому, якщо треба стійкість до довгої відмови host. Цю межу перевірити й описати в дипломі.

UI confirmation — конкретний план: target, environment, route/all clients, тривалість, максимальний вплив, restore. У CI його замінює попередньо схвалена versioned policy, а не interactive prompt. Safety lever вимикає нові runs і наказує прибрати активні faults. Аналогічні stop conditions уже є у AWS FIS; це необхідна властивість, а не унікальність. [AWS stop conditions](https://docs.aws.amazon.com/fis/latest/userguide/stop-conditions.html).

## 14. Experiment model і lifecycle

ExperimentDefinition — versioned template. ExperimentRun — виконання незмінного resolved plan. Не зберігати результат поверх definition.

Модель: environment, snapshot, target selector → resolved targets, fault ID/version, parameters/units, workload reference, baseline/fault/recovery windows, hypothesis predicates, expected observations, abort predicates, minimum samples, safety policy version, rollback plan, evidence IDs, adapter version, random seed для підтримуваних випадкових faults.

```yaml
apiVersion: seism/v1alpha1
kind: Experiment
name: checkout-with-slow-redis
environment: local-demo
target:
  dependency: orders-to-redis
  scope: route
fault:
  type: tcp.latency
  parameters: { addedLatencyMs: 2000, direction: downstream }
  durationSeconds: 60
workload: checkout-fixed-rate
windows: { baselineSeconds: 60, recoverySeconds: 60 }
hypothesis:
  metric: checkout.business_success_ratio
  operator: gte
  value: 0.95
  scope: fault_window
  minimumSamples: 500
abort:
  metric: checkout.business_error_ratio
  operator: gt
  value: 0.50
  windowSeconds: 10
  minimumSamples: 30
  consecutiveWindows: 2
rollback: { strategy: remove_owned_proxy_rule }
```

State machine:

```text
Draft → Validated → Queued → Preparing → Baselining → Injecting
      → Observing → Restoring → VerifyingRecovery → Analyzing → Finished
```

Будь-який active state → Aborting → Restoring. Crash/disconnect → RecoveryPending. Окремі execution outcome: Completed, Aborted, InfrastructureFailed, CleanupFailed; hypothesis verdict: Passed, Failed, Inconclusive, NotEvaluated. Failed injection не означає «система не відмовостійка». Нуль запитів або недоступний measurement channel не можуть дати Passed.

Довговічність: queued runs, transitions, action receipts і lease у PostgreSQL; polling BackgroundService забирає роботу транзакційно. Channel<T> лише wake-up optimization, не єдине сховище черги. Доставка команд at-least-once, `runId/actionId` і fencing забезпечують deduplication/ownership; exactly-once не обіцяється.

## 15. Scenario Designer

ScenarioDefinition містить versioned DAG/timeline actions: `offset`, `duration`, `dependsOn`, `target`, `fault/workload`, `preconditions`, `cleanup`. Relative offset відраховується від monotonic experiment start. Зберігати planned та actual start/end для кожної action.

Приклад майбутнього сценарію:

```text
00:00 → 02:00  traffic ×5
00:30 → 02:00  Redis latency +500 ms
01:00 → 02:00  Payment stub unavailable
01:30 → 02:00  PostgreSQL CPU pressure
02:00          remove faults, restore traffic, verify recovery
```

Тривалості явні: `02:00 restore` не є магічною командою, що знає всі чужі effects. Cleanup виконується у reverse dependency order, лише для owned actions. Паралельні мутації одного target блокуються; resource conflict map перевіряється до run. Якщо scheduler запізнився більше за tolerance, abort, а не виконання всіх накопичених actions одразу.

MVP: fixed baseline → один fault → restore → recovery, плюс кілька послідовних experiments як suite. Формат Scenario резервується, але візуальний timeline editor, concurrent multi-fault scheduler і stress workloads — v1/v2. Саме цей scope cut заощаджує кілька тижнів.

## 16. Dependency risk analysis

Починати з entrypoints/business flows, позначених людиною: Checkout critical=1.0, Recommendations optional=0.3. Без business context центральність не дорівнює критичності.

| Алгоритм | Користь | Застереження |
|---|---|---|
| Reverse reachability, BFS | Кандидатна зона впливу dependency fault | Верхня межа, не доказ фактичного падіння |
| Fan-in/fan-out | Shared dependency і потенційна концентрація ризику | Кількість зв’язків не дорівнює traffic/importance |
| SCC | Циклічні залежності й можлива cascade/retry feedback | Сам цикл не доводить збій |
| Dominators / cut analysis | Dependency лежить на всіх змодельованих шляхах critical flow | Корисно тільки за коректної моделі альтернатив |
| Shortest paths | Зрозуміле пояснення можливого propagation route | Не «найкритичніший» шлях автоматично |
| Weighted path latency | Budget/critical path для trace DAG конкретного flow | Граф із циклами не має простого longest path |
| Betweenness/PageRank | Додаткове ранжування великих графів | Не потрібно для дипломного ядра |

MVP: reverse BFS, fan-in, SCC, flow-weighted coverage. SPOF — **candidate**: спільна required dependency без відомого незалежного failover/fallback. Один логічний DB node може бути HA cluster; багато контейнерів можуть мати один спільний failure domain. Потрібні replica/failure-domain facts або позначка unknown. «No fallback detected» завжди означає обмеження спостереження.

Прогноз impact rules залежить від relation, sync/async, timeout/fallback observations. Async consumer outage може проявитися backlog і відкладеною обробкою, не негайним HTTP error.

## 17. Recommendation Engine без AI

Детермінований pipeline:

1. Вибрати templates, сумісні з technology/protocol/role.
2. Перевірити agent capabilities, route readiness, дозволи й telemetry/workload readiness.
3. Визначити зачеплені critical flows і unknown coverage.
4. Оцінити ризик, новизну перевірки та execution cost.
5. Показати ranking із доказами й причиною unavailable.

Початковий heuristic score, усі factors у [0,1]:

```text
priority = 100 × (0.35 business_impact + 0.20 shared_dependency
               + 0.15 untested_coverage + 0.15 past_failures
               + 0.15 missing_resilience_evidence)
```

Confidence і observability — окремі колонки, не прихований multiplier, що замітає невідомі critical dependencies вниз списку. Низька evidence quality → «спочатку підтвердити маршрут», а не автоматичний запуск. Missing evidence — стимул перевірки, не вирок про відсутність захисту. Ваги фіксуються до evaluation і потім налаштовуються тільки на training set.

Приклад за заданих Checkout flows: PostgreSQL outage і Payment timeout — critical; Redis latency — critical, якщо Redis required, або перевірка fallback, якщо optional; RabbitMQ outage — залежить від delivery SLO; Notifications outage — low лише якщо невчасне повідомлення прийнятне за контрактом. Універсального «RabbitMQ завжди medium» немає.

Кожна Recommendation: `templateId`, target, compatible capability, factor breakdown, evidence refs, prerequisites, risk label, expected observations. Не виконувати рекомендації без resolved plan/safety checks.

## 18. Telemetry architecture

OpenTelemetry — стандартизовані signals/transport/instrumentation, **не готове сховище й не автоматичне всезнання**. [OTel signals](https://opentelemetry.io/docs/concepts/signals/).

MVP data path:

- Apps → OTLP → один OTel Collector Contrib.
- Traces → Jaeger із короткоживучим demo storage; на завершення run зберігати bounded trace evidence/excerpts і normalized interactions у PostgreSQL, щоб звіт не залежав від restart Jaeger.
- Metrics → Collector Prometheus exporter → Prometheus із persistent local volume і обмеженою retention.
- Logs → structured container logs + correlation IDs; вибрані excerpts у report. Повноцінний log search/Loki — поза MVP.
- Analyzer → Prometheus query API + version-pinned Jaeger query API через власні query adapters. OTel Collector не використовувати як query database.

Не писати свій OTLP receiver і time-series backend. Runtime graph builder використовує trace query adapter та нормалізацію client/server spans. Готовий Service Graph Connector можна використати як додаткове джерело edge metrics, але aggregated graph metrics не замінюють trace evidence. [OTel service graph connector](https://github.com/open-telemetry/opentelemetry-collector-contrib/blob/main/connector/servicegraphconnector/README.md).

У bounded demo — 100% tracing; це явно частина експериментального профілю. Sampling, dropped spans, exporter queue loss, clock skew і instrumentation gaps відображаються в coverage. HTTP boundaries передають W3C trace context; messaging — propagation і span links, а не штучний synchronous parent chain.

Метрики:

| Рівень | Обов’язково | Додатково за instrumentation |
|---|---|---|
| Business/workload | offered/achieved RPS, business success, assertion failures, timeout count | duplicate/missing orders/messages |
| HTTP/services | total/error counts, duration histogram, P50/P95/P99, in-flight | retries, timeout/fallback counters, breaker state |
| Container | CPU utilization, memory working set/limit, restart count | IO/network, pressure |
| PostgreSQL | client span latency/error; availability probe | pool wait/usage, locks, DB metrics exporter |
| Redis | client span latency/error; availability | hits/misses/evictions через client/exporter |
| RabbitMQ | доступність і demo delivery assertions | ready/unacked count, publish/delivery rates, age of message |
| Kafka, пізніше | consumer lag, broker health | partition-specific offsets/ISR |

Retries і circuit-breaker state не виникають автоматично з OTel у всіх бібліотеках; demo експортує explicit custom metrics. CPU/RAM беруться Docker stats для container profile або OS process observations для managed native profile. Host-wide RAM, process working set і container working set не вважати однаковими метриками без визначення scope.

Business metrics рахувати на ingress/workload, не сумувати server+client attempts. Retry attempt error rate окремо від user-visible error rate. P95 агрегувати з histogram buckets, не усереднювати P95 сервісів. P99 за малої вибірки позначати нестабільним. Semantic convention version/normalization pin є частиною compatibility contract.

### Мінімальний telemetry binding contract MVP

- Кожний target instrumentation profile задає resource attributes `service.namespace`, `service.name`, `service.instance.id`, `seism.environment_id`, `seism.session_id`. Session ID ідентифікує конкретне test deployment; він незмінний у межах run, новий після перевідкриття лабораторії. Відображення на logical/deployment resource перевіряється до run; missing/ambiguous mapping блокує відповідні assertions.
- Collector pipeline із pinned configuration переносить environment/session/service identifiers у Prometheus labels через явний resource-to-label mapping: `seism_environment_id`, `seism_session_id`, `service_namespace`, `service_name`. Не покладатися на різні exporter defaults. Query templates отримують параметри з immutable resolved run plan; довільний user-supplied PromQL у MVP не виконується.
- Workload harness експортує `seism_flow_attempts_total`, `seism_flow_success_total`, `seism_flow_errors_total`, duration histogram із labels environment/session/flow, а також `seism_run_id`. Run ID не додається до всіх application metrics: telemetry app instances прив’язуються через environment/session + measurement windows і exclusive run. У bounded demo cardinality workload run labels обмежена retention.
- Exact business assertion counts/workload timestamps harness також записує у run artifacts. Prometheus rolling rates використовуються для live abort; фінальний verdict звіряється з exact harness counters і schema assertions. Не оголошувати approximate `increase()` на границях вікна точним обліком платежів/замовлень.
- Workload HTTP requests несуть W3C trace context; run ID додається у root span як `seism.run_id`. Для application spans без цього атрибута membership визначається trace ID + validated session/interval; async links аналізуються як окремий вид доказу. Чужі sessions не потрапляють у report.
- Prometheus scrape interval у demo 2 s; analyzer refresh 2 s. Healthy channel: успішний query/export, останній scrape sample ≤10 s, session heartbeat ≤10 s, достатня кількість samples для конкретного abort predicate. Telemetry exporter queue loss/dropped spans знижують completeness. Request counter без нових запитів — не proof of freshness; потрібен heartbeat і workload progress.
- До injection усі потрібні observations мають успішно пройти baseline і min-sample checks. Під час fault stale/error channel або відсутність workload progress понад 10 s → abort і припинення renewal; агент прибирає fault за lease bound. Одна мережа/сам target не може бути єдиним каналом керування cleanup.
- Coordinator фіксує actual action times після effect receipt. Усі hosts використовують UTC синхронізацію; local profile — одна фізична машина з Docker runtime і/або native processes. Вікна baseline/fault/recovery й ingestion grace (початково 10 s для bounded demo) зберігаються у run. Traces із неприпустимим clock skew/невизначеним window позначаються incomplete. Для асинхронної доставки horizon задається flow contract.

MVP не підтримує автоматичне вгадування довільних business metric names. Профіль demo фіксований; сторонній проєкт надає mappings/workload contract або отримує лише технічні assertions із відповідним обмеженням висновку.

Analyzer ділить run на warm-up, baseline, fault, recovery; кожне вікно має час, count, completeness і workload fingerprint. Late telemetry очікувати bounded ingestion grace. Дані, що не надійшли вчасно, дають Inconclusive або revised report version, а не тихе переписування висновку.

## 19. Blast Radius Detection

Мета: зіставити **predicted candidate impact** із **observed degradation**, а не заявити доведений root cause з однієї кореляції.

Перед run: зафіксувати snapshot і прогноз P — reverse-reachable resources/flows із урахуванням scope fault, relation і known fallback. Route fault Orders→Redis не прирівнювати до повного Redis outage для всіх клієнтів.

Після run: для кожного спостережуваного ресурсу порівняти baseline та fault window. Приклад початкового degradation rule: error ratio зросла ≥5 percentage points або latency P95 перевищила max(1.5×baseline P95, baseline P95+100 ms), при достатньому sample count і стабільному offered load. Реальні thresholds задаються per flow; це не універсальна фізична константа.

Actual set A містить лише ресурси з доказом погіршення/порушення predicate. Зберігати evidence tier:

- Direct: ін’єкція підтверджена на target.
- Trace-supported propagation: failing/slow interaction path у вікні fault.
- Metric-correlated: метрики змінилися, але causal path не встановлено.
- Unobserved: недостатньо даних; не фарбувати зеленим.

Показувати: `predicted_and_degraded`, `unexpected_degraded`, `predicted_not_degraded`, `unknown`. Останні два не тотожні: fallback може реально захистити сервіс; missing instrumentation не доводить захист.

Приклад: прогноз Redis → Orders → Checkout; спостережено також Gateway і NotificationService. Gateway може бути просто пропущеним deployment/logical mapping, а Notifications — shared-pool contention чи реальним каскадом. UI показує candidate explanation і trace/metric evidence; нове ребро створюється лише за відповідним interaction evidence, не через одночасне почервоніння двох вузлів.

Для доказовості: baseline без fault, однакова workload, повторні runs, matched control flow, recovery reversal, healthy/unhealthy demo variants. Async effects аналізуються у довшому recovery window. Multi-fault attribution відкладено. Точність «actual radius» оцінюється щодо контрольованого ground truth, а не власних alarms.

## 20. Architecture Drift

Порівнювати три окремі проєкції: declared/static, runtime-observed, user-asserted; усі в одному environment/revision/deployment window.

- Runtime-only dependency: не знайдена статично, але спостерігалася; candidate hidden dependency.
- Static-only: configured, але не спостерігалася в цьому workload; може бути dormant path.
- Technology/version drift: configured vs actual image/telemetry.
- Route drift: новий endpoint або bypass fault proxy.
- Instance drift: нова replica; не обов’язково зміна логічної архітектури.

MVP: додані/змінені edges і позначка not-observed. Не називати кожний runtime-only edge «недокументованою помилкою»; exporter/instrumentation differences й неповний config scan теж можливі. Повідомлення про removed edge потребує достатнього coverage, а не відсутності span у короткому вікні.

## 21. UI/UX та вибір клієнта

Рекомендація: **React + TypeScript у браузері, ASP.NET Core API, React Flow для architecture graph**. Control Plane віддає готові static assets; користувачу не потрібен окремий frontend server. Переважна частина domain/agent/discovery/analyzer коду лишається C#.

| Варіант | Сильна сторона | Недолік для цього проєкту |
|---|---|---|
| Blazor | Більше C#, один ecosystem | Graph UI все одно потребуватиме JS interop/перевірки компонентів |
| React + ASP.NET Core | Graph tooling, browser доступ, зручний remote UI | Потрібен TypeScript і frontend build |
| WinUI | Хороший Windows desktop | Не покриває Linux/macOS клієнт |
| Avalonia | Desktop Windows/Linux/macOS | Окрема упаковка; графічний editor складніший за web integration |
| MAUI | Mobile + Windows/macOS | Linux не входить до основного офіційного переліку; mobile тут зайвий |

React Flow дає базові graph interactions; auto-layout і domain semantics проєктуються окремо. Avalonia — кандидат для майбутньої оболонки, якщо з’явиться потреба. [React Flow](https://reactflow.dev/learn), [Avalonia platforms](https://docs.avaloniaui.net/docs/supported-platforms), [MAUI platforms](https://learn.microsoft.com/en-us/dotnet/maui/supported-platforms).

Основний workflow:

1. **Import:** repository/Compose, environment, opt-in targets, telemetry endpoints, workload. Показати coverage і потрібні proxy routes.
2. **Project Explorer:** resources, snapshots, runs; Architecture Graph по центру; праворуч selected node: technology/evidence, dependencies, resilience facts, suggested tests.
3. **Experiment:** target/route scope, fault units, baseline/workload, measurable hypothesis, abort thresholds, permissions, dry-run plan, confirmation.
4. **Running:** topology, actual metrics, timeline of actions, signal freshness, Stop & Restore. Колір + текст/icon: healthy, degraded, failed, unknown.
5. **Report:** execution outcome, verdict, recovery state; predicted/observed impact; evidence; unknowns; recommendations; compare run; export JSON/Markdown/HTML.

Не називати unknown вузли healthy. Не дозволяти кнопці Start обходити preflight. Користувач редагує mappings і assertions; AI пояснення візуально відділяється від deterministic facts.

## 22. Backend modules та взаємодія

Логічні модулі: Projects/Access, Discovery, Architecture, Capabilities/Catalog, Recommendations, Experiments, Telemetry, Reports, Agents, Safety, Audit. У MVP це namespaces/folders і невелика кількість projects, а не 12 окремих databases і сервісів.

Усередині процесу — typed services і звичайні calls; domain events лише там, де вони спрощують workflow. Не потрібні Kafka, Redis, RabbitMQ, distributed event bus, event sourcing або Kubernetes для самої платформи.

Критичні API: import project, scan environment, get graph snapshot, list capabilities, recommend experiments, validate plan, start/abort run, get report, get run events, agent command/receipt/heartbeat endpoints. Mutations мають idempotency key; abort не залежить від live UI connection. Accepted start повертає run ID, а не синхронно чекає завершення.

Якщо після диплома потрібен scale-out: першим відділяти ingestion/analysis через telemetry volume; privileged execution вже ізольовано agent-ом. Discovery і Catalog не мають причини ставати microservices до виміряного bottleneck.

## 23. Chaos Agent

Окремий lightweight .NET Worker Service поруч із target runtime: Docker daemon або native OS process host. Agent може працювати локально; remote Linux profile — продовження. Для MVP він не generic remote shell. Native managed-process запуск має explicit approved command/argument vector, не довільний текст команди з experiment parameters.

Command envelope: schema version, agent/environment ID, run/action ID, exact targets, fault ID, validated parameters, policy hash, issued/expires, nonce, lease/fencing token. Команди: Inventory, Prepare, Apply, Restore, Verify, Cancel; ніякого `exec arbitrary command`.

Remote connection: outbound HTTP/2 gRPC command stream поверх mTLS; для MVP local install — loopback endpoint із одноразовим pairing і збереженим agent credential. Це один protocol surface з local/remote security profiles; remote multi-tenant operation не є дипломним scope. gRPC між .NET executable-компонентами виправданий typed streaming; між внутрішніми модулями його немає.

Agent independently перевіряє allowlist, policy limits, identity, expiry, dedup і capability. Control Plane не може передати параметр, який локальна policy забороняє. Inventory повідомляє OS, Docker context, supported faults і permission gaps.

Local journal: SQLite або append-only atomic journal; рекомендую SQLite для action status/restore records, бо він доступний без Control Plane PostgreSQL. Зберігати лише мінімальні non-secret state. При конфлікті двох agents використовувати environment ownership і fencing; MVP допускає одного agent per environment.

Docker socket фактично надає високі привілеї щодо host. Label allowlist захищає від помилки trusted agent, але не від повністю скомпрометованого agent. Для MVP використовувати dedicated test Docker environment; production agent і hostile multi-tenancy не підтримуються.

## 24. PostgreSQL database model

Рекомендую schema `core` для control data, `arch` для snapshots, `runs` для виконань, `analysis` для висновків. Це логічні schemas однієї PostgreSQL instance. UUID IDs, `timestamptz` UTC, explicit foreign keys, revision numbers для mutable definitions. Імена нижче — SQL-level дизайн; міграції ще не створено.

| Таблиця | Основні поля / ключі |
|---|---|
| core.users | id PK, external_subject nullable unique, display_name, status |
| core.projects | id PK, name, repository_ref, created_by FK users, created_at |
| core.project_members | project_id + user_id PK/FK, role |
| core.environments | id PK, project_id FK, name, classification, runtime_profile, docker_context_ref nullable, launch_profile_ref nullable, policy_id |
| core.agents | id PK, environment_id FK, certificate/key fingerprint, version, capabilities JSONB, last_seen, status |
| core.safety_policies | id PK, version, environment_id FK, limits JSONB, allowlist JSONB, immutable_hash |
| core.secret_refs | id PK, environment_id FK, provider, locator; **без plaintext secret** |
| core.adapters | id PK, adapter_key, version, contract_version, manifest JSONB, digest; unique key/version |
| core.fault_definitions | id PK, fault_key, version, parameter_schema JSONB, risk, effect_scope, reversibility |
| arch.system_snapshots | id PK, environment_id FK, source_revision, input_hashes JSONB, collected_at, window_start/end, coverage JSONB, model_version |
| arch.resources | id PK, environment_id FK, stable_key, first_seen; unique environment/stable_key |
| arch.snapshot_resources | snapshot_id + resource_id PK/FK, kind, roles JSONB, name, identity JSONB, metadata JSONB |
| arch.dependencies | id PK, snapshot_id FK, source_resource_id, target_resource_id, relation, protocol, operation_key, semantics JSONB, score, status |
| arch.evidence | id PK, snapshot_id FK, family, producer, locator, observed_start/end, revision, quality, correlation_key, redacted_payload JSONB |
| arch.dependency_evidence | dependency_id + evidence_id PK/FK, support_kind |
| arch.technology_facts | id PK, snapshot_id/resource_id FK, technology_key, version_text, state, evidence_id FK |
| arch.manual_assertions | id PK, environment_id, resource/edge identity JSONB, assertion JSONB, author, reason, expires_at |
| core.business_flows | id PK, project_id FK, key, criticality, definition JSONB, workload_ref |
| runs.experiments | id PK, project_id FK, name, current_version |
| runs.experiment_versions | experiment_id + version PK, definition JSONB, hash, created_by/at |
| runs.scenarios | id PK, project_id FK, name, version, timeline JSONB; reserved for v1 |
| runs.experiment_runs | id PK, environment_id FK, experiment_id/version FK, snapshot_id FK, status, resolved_plan JSONB, policy_hash, started/ended_at |
| runs.fault_actions | id PK, run_id FK, adapter_id/fault_id FK, target JSONB, planned/actual times, state, lease_epoch, restore_receipt JSONB |
| runs.run_events | run_id + seq PK, action_id nullable, occurred_at, type, payload JSONB |
| runs.agent_commands | id PK, agent_id/run_id/action_id FK, idempotency_key unique, expires_at, status, receipt JSONB |
| runs.run_leases | environment_id PK/FK, run_id FK, owner_agent_id, epoch, expires_at |
| runs.observations | id PK, run_id/action_id FK, resource_id FK nullable, window, type, captured_at, source_ref, evidence JSONB, completeness |
| runs.metric_definitions | id PK, key unique, unit, semantic_type, canonical_query_template |
| runs.metric_summaries | id PK, run_id FK not null, resource_id FK nullable, metric_id FK not null, scope_key non-null, window, n, sum, min/max, histogram JSONB, source_query_ref, completeness; unique run/scope_key/metric/window |
| analysis.experiment_results | run_id + report_version PK, verdict, execution_outcome, recovery_state, predicates JSONB, limitations JSONB |
| analysis.resource_impacts | run_id + resource_id + report_version PK, predicted, observed_state, evidence_tier, evidence_refs JSONB |
| analysis.recommendations | id PK, snapshot_id/run_id nullable FK, target JSONB, template_key, factors JSONB, evidence_refs JSONB, state |
| analysis.report_artifacts | id PK, run_id FK, report_version, format, storage_ref, sha256, created_at |
| core.audit_events | id PK, actor, environment_id/run_id, operation, decision, occurred_at, redacted_details JSONB |

Observation — факт/вибірка для run; MetricDefinition — опис метрики; MetricSummary — агрегат. Не записувати кожну секунду кожну raw метрику в ORM. Prometheus зберігає часові ряди, Jaeger — raw traces; report artifacts/summaries містять достатньо зафіксованих доказів для відтворення висновку.

У кожного dependency endpoints мають існувати в тому самому snapshot: composite FK на snapshot_resources або equivalent constraint у міграції. Заборонити cross-environment edges. Relation/protocol/operation normalized non-null sentinel утворюють unique edge key разом зі snapshot/source/target. Resource stable identity і snapshot-local attributes не змішувати.

Індекси: snapshots(environment_id, collected_at); dependencies(snapshot_id, source_resource_id) і (snapshot_id, target_resource_id); evidence(snapshot_id, correlation_key); runs(environment_id, started_at); run_events(run_id, seq); observations(run_id, captured_at); commands(agent_id, status, expires_at); audit(environment_id, occurred_at). JSONB GIN додавати лише для реальних queries.

За малих обсягів partitioning не потрібен. Retention: demo traces коротка, metrics кілька днів, normalized evidence/report — за політикою користувача; точні ліміти перевірити на benchmark. Run зберігає hashes версій workload/config/adapters, щоб порівняння не було між різними системами.

## 25. Real-time

| Технологія | Коли підходить | Рішення |
|---|---|---|
| SignalR | Live statuses, groups per run, reconnect support, .NET інтеграція | **MVP UI** |
| Raw WebSocket | Власний binary/high-throughput protocol | Зайва ручна робота |
| SSE | Server→client events + REST mutations | Хороша проста альтернатива, але не друга реалізація MVP |

SignalR підтримує WebSocket/SSE/long polling transports; не треба розробляти всі три самостійно. [SignalR overview](https://learn.microsoft.com/en-us/aspnet/core/signalr).

UI stream — доставка повідомлень, не source of truth. Event sequence `seq`, GET events after cursor і current run snapshot забезпечують resync після reconnect. Надсилати bounded metric summaries 1–2 рази/с, не raw spans. Slow consumer отримує coalesced updates і resync marker; Stop/Restore йде через authenticated API. Live agent command channel відокремлений від browser SignalR.

## 26. Security і threat model

Protected assets: host/Docker, target data, secrets, experiment plans, telemetry, authority to issue faults. Trust boundaries: browser→API; API→agent; agent→Docker/proxy; repo/config→parser; target telemetry→analyzer/AI; third-party plugin→broker.

| Загроза | Захист | Межа |
|---|---|---|
| Browser-driven запуск через CSRF/DNS rebinding | Loopback binding, auth bootstrap, strict Host/Origin, SameSite+CSRF для cookies, no wildcard CORS | localhost сам по собі не auth |
| Викрадена agent identity | mTLS remote, short-lived enrollment, revoke/rotate keys, scoped environment | Компроміс host поза повним захистом app |
| Replay/duplicate command | run/action IDs, nonce/expiry, dedup journal, fencing | At-least-once доставка |
| Malicious experiment parameters | JSON schema + semantic bounds + allowlist, no shell interpolation | Перевірка на API й agent |
| Privilege escalation | Separate process/user, мінімальний Docker/test context, no arbitrary exec | Docker socket лишається high privilege |
| Malicious repository | Read-only parsing, root/path/size limits, no build/import execution | Native parser bugs потребують isolation/updates |
| Malicious telemetry | Tenant/env binding, request/size/cardinality limits, escaping | Telemetry — недовірений input |
| Secret leakage | refs у DB, redaction перед persistence/AI, OS credential store/CI secrets | Не обіцяти ідеальний regex scrub |
| SSRF через probe/proxy | Тільки resolved approved routes, reject arbitrary redirects/metadata addresses | External targets потребують окремого scope |
| Plugin supply chain | Built-ins only MVP; pinned versions/digests, permissions | Signature не робить plugin безпечним |
| AI prompt injection з logs/source | Treat as data, structured context, no tools/write/run authority | Відповідь AI все одно перевіряється |

RBAC: Viewer читає; Editor редагує mappings/definitions; Operator запускає дозволені plans; Admin enroll agents і змінює policy. MVP один local owner із тими самими authorization policies; team identity/OIDC додається у v1. Мінімальний local owner auth потрібен від першого runnable release.

TLS обов’язковий для remote. Для loopback cleartext transport допустимий тільки local profile з credential і strict binding; якщо sockets проходять Docker/remote network, використовувати TLS або іншу захищену boundary. Agent management/proxy/telemetry ports не публікувати назовні.

Command signing: authenticated channel + expiry/dedup достатні для bounded MVP threat model. Detached signatures із agent-local trust policy потрібні, якщо commands проходять через недовірене сховище/transport; не додавати саморобну crypto. Підпис trusted Control Plane не рятує від його компрометації — локальна policy agent-а лишається обов’язковою.

Audit: хто/коли/який plan/policy/target, preflight decision, apply/restore receipts, failures. Append-only для звичайного app API; cryptographic tamper-evidence — майбутнє. Production execution не є доступною функцією MVP.

## 27. Deployment та CI/CD

Плановані diploma runtime profiles: **Linux containers** на Docker Engine/Compose (Windows host через Docker Desktop/WSL2) та **managed native process** (спочатку Windows/.NET demo, native Agent). Browser/Control Plane кросплатформні. Жоден profile ще не verified. Linux native parity/macOS — тільки після smoke-tests; Windows containers і host network faults на Windows/macOS — поза обов’язковим MVP. Target не потребує Dockerfile/Compose для native profile, навіть якщо PostgreSQL/telemetry самої Seism запущені в Docker.

Deployment profiles:

- Local: Control Plane + PostgreSQL + Collector + Prometheus + Jaeger + proxies; agent поруч із обраним target runtime. Platform infrastructure може бути в Docker; target — у Compose або managed native session. Native Windows Agent має бути на Windows host. Один documented workflow per supported profile; target Compose project окремий від platform Compose project.
- Docker: pinned images, persistent control storage/journal, internal networks, мінімум exposed ports. Docker API доступ має лише agent; UI/API не отримують socket.
- Remote: v1, outbound paired agent на dedicated Linux test machine; контрольовані TLS/cert rotation.
- CI: ephemeral target Compose environment, workload/telemetry warm-up, immutable experiment suite, artifacts, cleanup у `always/finally` плюс agent watchdog. Cleanup job не замінює watchdog.

CLI commands conceptual: `scan`, `plan`, `run`, `report`, `abort`. Exit codes: 0 — assertions passed і cleanup verified; 1 — resilience assertions failed; 2 — infrastructure/inconclusive; 3 — safety rejected; 4 — cleanup failed. CI policy визначає, які outcomes блокують build; `inconclusive` не видавати за зелений тест.

Перший CI adapter — GitHub Actions як приклад, не три повноцінні інтеграції. GitLab CI/Azure DevOps потім запускають той самий CLI. Для pull requests із forks не видавати privileged Docker/socket або production credentials недовіреному коду. Безпечний demo runner — isolated, disposable environment.

## 28. AI: корисний scope і ціна

**AI не потрібен для працездатності MVP.** Якщо є резерв, зробити одну optional функцію — пояснення завершеного звіту з evidence links. Graph, safety, ranking, injections, predicates і verdict лишаються deterministic.

| Функція | Реальна користь | Обмеження / етап |
|---|---|---|
| Experiment suggestions | Пояснити, чому deterministic engine запропонував test | Не створює нові факти; v1/optional demo |
| Experiment report | Перетворити results/evidence у зрозумілий текст | Найкращий перший AI feature |
| Root cause assistant | Зібрати candidate cascade з trace evidence | «Сумісно з даними», не доведений cause |
| Resilience recommendations | Обговорити timeout, bounded retry, circuit breaker, fallback, bulkhead | З tradeoffs; retries можуть погіршити outage |
| Natural language query | Translate питання в read-only graph queries | Валідація query; без shell/SQL mutation |

На «Що станеться, якщо Redis помре?» відповідь до експерименту: можливі flows, відомі/невідомі fallback, evidence і рекомендований тест; не твердження про майбутній фактичний результат.

Provider contract: `IResilienceExplanationProvider.Explain(VersionedEvidenceBundle, options)` → structured claims із evidence IDs, uncertainties, recommendations. Provider config містить endpoint/model/cost budget/timeout і data policy. Реалізувати no-AI template provider + один remote або local provider; не п’ять SDK одночасно. Generic OpenAI-compatible HTTP adapter можливий для підтримуваних endpoints, але capabilities/auth/schema різних providers перевіряються окремо.

Gemini має free tier для частини моделей із лімітами; pricing page описує використання контенту free tier для поліпшення продуктів. Groq має Free tier, quotas залежать від моделі/акаунта; Mistral описує free experimentation. Це придатно для синтетичного demo, але не гарантований безкоштовний production backend. Перевіряти чинні account/region terms перед використанням. [Gemini pricing](https://ai.google.dev/gemini-api/docs/pricing), [Groq billing](https://console.groq.com/docs/billing-faqs), [Groq limits](https://console.groq.com/docs/rate-limits), [Mistral experimentation](https://mistral.ai/news/mistral-vibe-2-0/).

Локально: Ollama/llama.cpp-compatible endpoint із моделлю, ліцензія й hardware requirements якої перевірені для конкретного deployment. Немає плати за API, але є RAM/GPU/електроенергія, latency і операційна вартість. Не фіксувати назву «безкоштовної назавжди» моделі в domain design.

Privacy: за замовчуванням не відправляти source/raw logs/secrets; лише redacted graph summaries і results, explicit opt-in, bounded excerpts. Provider error не впливає на report verdict. Cache explanations за hash context/prompt/model, budget caps, schema validation. Якщо claim не має evidence ID — відхилити/позначити як загальну пораду. Не потрібні fine-tuning, vector DB, autonomous agents або write access до production code.

Безкоштовними в продукті логічно залишити local graph/import, deterministic recommendations, local experiments і reports; можливе стартап-продовження — team governance, managed CI/remote agents і collaboration. Це гіпотеза моделі, не обіцянка монетизації.

## 29. Конкуренти: що вже є

Позначення: «не підтверджено» означає відсутність перевіреного підтвердження в переглянутій документації, а не доказ відсутності. Таблиці — огляд документації станом на дату документа, не hands-on benchmark, не тарифна пропозиція. Seism — **запланований** scope.

| Продукт | Local use / Kubernetes | Docker / polyglot | Discovery і source | Technology-aware tests / impact | AI / доступність / setup |
|---|---|---|---|---|---|
| Seism, план | Локальний Compose або managed process; K8s не потрібен | Runtime/proxy faults не залежать від мови; native OS scope перевірити | Config/launch+OTel evidence; narrow C# rules optional | DB/cache templates; predicted/observed comparison планується | AI optional; license ще не обрано; setup треба виміряти |
| Gremlin | Hosts/containers/K8s; K8s не обов’язковий | Container/service-oriented; polyglot faults | Automatic DNS/socket dependencies; repo-wide source analysis не підтверджено | Reliability tests для dependencies, health/results/risk intelligence | Є Foresight AI: chat/reports/recommendations; комерційний продукт, entitlement перевіряти; потрібні agents/config |
| Chaos Mesh | K8s-native control plane; локально через кластер | Pods/containers; polyglot infrastructure faults | K8s selectors/resources; repository-wide source fusion не підтверджено | Широкі faults, workflows, status checks; observed-radius parity не встановлено | Open source; AI feature не підтверджено цими sources; потрібен K8s |
| LitmusChaos | Документована установка ChaosCenter на K8s | Application/node/cloud experiments; polyglot | K8s/execution resources; source fusion не підтверджено | Fault catalogs, probes, orchestration; звіт не тотожний causal blast radius | Open source; є MCP tooling, що не доводить autonomous AI analysis; setup infrastructure |
| Microsoft Dev Proxy | Локальний CLI, K8s не потрібен | API faults для різних stacks; не container controller | URL/API discovery; не загальний system/source graph | HTTP failure/throttling/latency, contextual guidance; API scope | Free/open source; local LM integration documented; простий API workflow |
| AWS FIS | Managed AWS; локальний Compose не основний scope; K8s не обов’язковий | AWS resource/agent actions; polyglot | AWS targeting/scenarios; repo-wide source model не підтверджено | AWS-specific faults, stop conditions, CloudWatch-based checks/results | Комерційний AWS service; AI assistance в цьому огляді не встановлено; IAM/cloud setup |
| Azure Chaos Studio | Managed Azure; K8s не обов’язковий | Azure resources/agents; polyglot | Workspaces resource discovery + scenario recommendation; source fusion не підтверджено | Azure faults/scenarios/reports; causal radius parity не встановлено | Workspaces preview; cloud-service terms; AI explanation не припускати з самого факту recommendations |
| Steadybit | Agents для Docker/hosts/K8s; K8s не обов’язковий | Standalone container faults; polyglot | Automatic extension-based target discovery, Landscape; source fusion не підтверджено | Timeline actions/checks, technology extensions, advice | Central platform + agents/extensions; open-source extensions не означають free platform; AI scope тут не встановлено |

Детальніше про overlap:

- **Gremlin — найближчий концептуальний конкурент:** автоматичні залежності, service-based tests, reliability results. Не стверджувати, що він «тільки ламає контейнери». [Dependencies](https://www.gremlin.com/docs/reliability-management-dependencies), [services/results](https://www.gremlin.com/docs/reliability-management-services).
- **Gremlin AI також уже існує:** Foresight описує natural-language queries, reliability reports та recommendations на основі environment/test data. Отже, AI report assistant чи graph chat самі по собі не відрізняють Seism. [Foresight overview](https://www.gremlin.com/docs/foresight-ai-overview), [Foresight Chat](https://www.gremlin.com/docs/foresight-ai-chat).
- **Chaos Mesh:** уже має fault orchestration і UI; його головна відмінність від запропонованого MVP — K8s-native deployment, а не відсутність складних сценаріїв. [Overview](https://chaos-mesh.org/docs/), [automatic restoration](https://chaos-mesh.org/docs/run-a-chaos-experiment/).
- **LitmusChaos:** control/execution planes та probes/scenarios — значне перетинання з Experiment Engine. Не прирівнювати open-source Litmus до всіх commercial Harness capabilities. [Architecture](https://docs.litmuschaos.io/docs/architecture/overview/), [installation](https://docs.litmuschaos.io/docs/getting-started/installation/), [Litmus site](https://litmuschaos.io/).
- **Dev Proxy:** безпосередньо конкурує за developer-first локальний API workflow; має free/open-source модель, API analysis і local-model integration. Seism має виправдати додаткові компоненти whole-system evidence/report. [Overview](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/overview), [guides](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/how-to/overview).
- **AWS FIS:** уже є guardrails, AWS action/scenario library та спостереження через CloudWatch. [Overview](https://aws.amazon.com/documentation-overview/fis/), [stop conditions](https://docs.aws.amazon.com/fis/latest/userguide/stop-conditions.html).
- **Azure Chaos Studio:** актуальна документація виходить за manual experiment builder: Workspaces discovers resources і рекомендує Scenarios; preview status треба врахувати. [Overview](https://learn.microsoft.com/en-us/azure/chaos-studio/chaos-studio-overview), [documentation](https://learn.microsoft.com/en-gb/azure/chaos-studio/).
- **Steadybit — важливий прямий конкурент тезі «без Kubernetes»:** extension-based discovery, standalone Docker targets, Landscape і timeline actions уже задокументовані. Отже, сам Docker support та graph-like explorer не є відмінністю; важливо перевірити local-first автономність і evidence fusion на реальних пілотах. [Discovery](https://docs.steadybit.com/concepts/discovery), [agent deployment options](https://docs.steadybit.com/install-and-configure/install-agent), [compatibility](https://docs.steadybit.com/quick-start/compatibility), [Landscape](https://docs.steadybit.com/use-steadybit/explorer/landscape).

Інші важливі аналоги: **Chaos Toolkit** має developer experiments, extensions і discovery command для integration capabilities/environment; це не слід плутати з повним automatic source architecture graph. **Toxiproxy** — прямий reusable backend, а не щось, що потрібно переписати. **Harness Resilience Testing** уже має discovery/control-plane experiment automation у своїй архітектурі; автоматизований graph-driven workflow не є незайнятою категорією. [Chaos Toolkit discovery](https://chaostoolkit.org/reference/usage/discover/), [Toxiproxy](https://github.com/Shopify/toxiproxy/blob/main/README.md), [Harness architecture](https://github.com/harness/developer-hub/blob/main/docs/resilience-testing/architecture.md).

Необхідний висновок: незаповнена ніша **не доведена**. Є можливість зробити зручніше для конкретного Compose developer workflow. Product moat може з’явитися з якісних identity mappings, перевірених templates, repeatable benchmark і реального adoption; сам вибір .NET або додавання LLM moat не створюють.

## 30. Реальна новизна й дослідницький внесок

Фраза «Architecture-aware polyglot chaos platform that automatically discovers dependencies and generates stack-aware resilience experiments» правдоподібно описує продукт, але сама по собі недостатня як твердження унікальності.

Захищуваний внесок диплома:

1. Evidence-based unified graph, який поєднує Compose/config та runtime observations і не приховує невизначеність.
2. Правила вибору experiments, що враховують graph, technology, capabilities і business hypotheses.
3. Метод порівняння predicted impact та observed degradation із coverage/evidence tiers.
4. Відтворювана експериментальна оцінка цих методів на polyglot systems із відомими дефектами.

Це **інженерний і експериментальний внесок**, а не заява про перший у світі алгоритм discovery чи root-cause analysis. Наукову новизну формулювати після систематичного literature review; огляд продуктів не доводить відсутності схожих академічних методів. Перший внесок може виявитися корисною інтеграцією, другий/третій — уточненими евристиками з оцінкою якості.

## 31. MVP: обов’язковий scope і відкладене

Робоче припущення: один студент має приблизно 20–25 зосереджених годин на тиждень протягом 24 тижнів. Якщо доступно 8–10 год/тиждень, чотири мови й rich UI потрібно скоротити; reserve не замінює робочі години.

**Обов’язкове ядро:**

- Один local owner, один agent, одне active experiment per environment.
- Docker Compose/Linux containers, inventory через Docker API; мінімальний managed Local Process profile без target Dockerfile/Compose. Native ownership/supervisor перевіряються spike, broad host process control не входить.
- Manifest/config detection .NET, Java, Node, Python; HTTP, PostgreSQL, Redis; RabbitMQ як detected broker/демонстраційна dependency.
- Manual mappings/critical flows, unified graph, provenance, configured vs observed labels.
- OTel HTTP interactions + перевірені Redis/PostgreSQL client spans у demo.
- Generic owned container/process stop/start; route latency/unavailable через Toxiproxy; HTTP 500/429/timeout через controlled fault proxy. Capability gating залежить від runtime profile і recovery readiness.
- Rule-based recommendations, одна action per experiment.
- Baseline/fault/recovery, assertion verdict, safe restore, journal/watchdog.
- Predicted vs observed impact для single-fault сценаріїв, простий runtime-only drift.
- Browser graph, live state, report export JSON/Markdown/HTML, CLI/API run.
- Два варіанти demo: fragile та resilient; benchmark з ground truth.

**Після стабільного ядра, тільки за резерву:** 3–5 C# syntax rules, RabbitMQ stop template, optional AI report explanation. Відсутність AI не означає незавершений диплом.

**Не в MVP:** K8s/Helm execution, arbitrary host processes, AST всіх мов, full automatic monolith-module reconstruction, Kafka semantic faults, DNS/kernel packet loss, CPU/memory/disk stress, destructive DB/cache operations, concurrent timeline faults, SaaS/multi-tenant platform, team SSO, autonomous code fixes, production testing.

Мінімальна унікальна демонстрація: graph + OTel підтвердження → dependency-specific recommendation → scoped fault → business assertion → trace/metric-supported impact → verified restore → improved-app повторний test. Потрібні Compose і хоча б один managed-process приклад без Docker target. Просто кнопка stop без evidence/гіпотези цього не забезпечує. Доданий native scope компенсувати optional features і UI polish після оцінки spike.

## 32. Demo Project

Повний демонстраційний варіант, сервіси навмисно малі:

```text
Browser Frontend → .NET Gateway → Java Orders → PostgreSQL
                                  │      │
                                  │      ├→ Redis
                                  │      └→ Payment stub
                                  └→ Python Recommendations → Redis
Java Orders → RabbitMQ → Node Notifications
```

Стрілки тут означають напрям використання/публікації, а не всі деталі graph model. Frontend — одна проста сторінка create/check order; Gateway також служить ingress Checkout business flow. Notifications фіксує доставку notification event; немає реальних email/SMS/payments.

Payment stub — керована тестова залежність, а не ще один великий бізнес-сервіс. Для correlation propagation messaging headers/links явні. Для кожного service зафіксувати runtime/framework version, OTel setup і `service.name`.

Demo v0 для першого end-to-end: Gateway + один API + Redis/PostgreSQL. Java/Python/Node і RabbitMQ додаються після того, як працює весь вертикальний цикл. Повна demo не повинна поглинути розробку платформи.

Відомі defects/variants:

- Fragile: Redis call без короткого timeout/fallback → Checkout latency cascade. Resilient: bounded timeout, optional cache fallback, explicit success assertion.
- Fragile: Payment retries без budget/idempotency. Resilient: idempotency key + bounded retry тільки для коректних transient failures.
- Fragile: synchronous notification dependency на critical path. Resilient: async/outbox demo за наявності часу; інакше delayed notification SLO окремо від Checkout.
- Runtime-only dependency: conditional Orders→Recommendations або іншого demo endpoint, пропущена supported static rules. Вмикається workload-ом; це benchmark case, не прихована підгонка результату.
- Resilient flow, не зачеплений Redis: контроль для false-positive blast radius.

Дані disposable, seed/reset поза measurement window. Workload fixed-rate/open-loop де можливо, щоб довгі responses не зменшували offered load і не приховували проблему. Зберігати achieved load, dropped iterations, concurrent clients і seeds.

## 33. Експериментальна частина диплома

Ground truth готується вручну до evaluation: ресурси/edges/technologies, business flow contracts, known defects і expected impact. Власний detector не може бути своїм ground truth.

Dataset: щонайменше три топології — monolith без БД, API+DB/cache, polyglot async demo; fragile/resilient та conditional-dependency варіанти. Правила налаштовуються на development examples; held-out configurations не редагуються під час evaluation. Якщо вибірка мала, прямо назвати її case study і не узагальнювати на всі проєкти.

| Метрика | Як рахувати | Запропонований acceptance target |
|---|---|---|
| Technology detection | Precision/recall/F1 по resource-tech facts | Precision ≥0.95 на supported matrix |
| Architecture discovery | Precision = TP/(TP+FP), recall = TP/(TP+FN) для logical nodes/edges окремо | Edge precision ≥0.90, recall ≥0.85 на covered flows |
| Fusion benefit | Compose-only vs runtime-only vs fused | Показати зміну F1 і unknown coverage; виграш не припускати |
| Execution latency | Agent received → effect verified; UI→agent окремо | P95 <3 s для proxy/stop actions без graceful shutdown budget |
| Restoration reliability | Owned effects removed / trials; service/business recovery окремо | 100/100 bounded laboratory cleanup trials, без твердження гарантії |
| Crash safety | Kill Control Plane/agent, disconnect, duplicated Apply/Restore | Жодного orphaned owned effect після recovery за доступного runtime і supported supervisor; результати per profile |
| Blast prediction | Precision/recall/Jaccard P vs independently labelled affected set | Jaccard ≥0.70 на single-fault covered cases |
| Observed impact detector | Precision/recall проти ground truth; unknown rate окремо | F1 ≥0.85 на supported scenarios |
| Telemetry overhead | Throughput, P95, CPU/RAM у matched conditions | Бажано <10% P95/throughput degradation у визначеному профілі |
| Developer experience | Time-to-first-valid-experiment на новому supported repo | Орієнтир ≤30 хв після prerequisites обраного runtime profile |

Усі targets — критерії перевірки дизайну, **не отримані результати**. Якщо прийнятний threshold не досягнуто, аналізувати причину, а не змінювати ground truth.

Важливо не плутати prediction accuracy і detector accuracy: prediction P оцінюється проти незалежного ground truth A*, а detector-produced A теж окремо оцінюється проти A*. Unknown resources не рахувати автоматично true negatives; показувати coverage-adjusted і total-system views.

Latency trials: щонайменше 30 repeats для selected cases із median/P95/range; 5–10 repeated load runs per configuration, random order і confidence intervals де доречно. Для cleanup 100/100 success не є «100% надійність»: навіть за незалежних однакових trials приблизна upper 95% failure-rate bound близько 3%; лабораторні trials ще й не покривають усі failures.

Overhead ablation: A — app+load без telemetry/proxy; B — telemetry; C — proxy без fault; D — full idle platform; E — actual fault. Не включати injection effect у «telemetry overhead». Ті самі hardware/CPU limits, warm-up, load і payload sizes. Результати наведені по runtime/SDK і service, а не лише усереднено.

Safety tests обов’язкові: production/unknown reject, чужий container reject, parameter overflow reject, agent restart із partial apply, expired lease, stale command, replay, missing telemetry, failed restore, changed target. Testcontainers/integration tests виправдані саме для таких stateful ризиків.

## 34. Фінальний технологічний стек і repository

| Компонент | Вибір | Навіщо |
|---|---|---|
| Core runtime | **C# / .NET 10 LTS**, актуальний supported patch | Стабільна основа на весь диплом і продовження |
| Backend | ASP.NET Core 10, REST/OpenAPI, BackgroundService | API, coordinator, durable job polling |
| UI | React + TypeScript + React Flow + прості charts | Interactive topology і live/report screens |
| Control DB | PostgreSQL 18, EF Core 10 + Npgsql compatible release | Transactions, definitions, evidence, reports |
| Agent journal | SQLite | Cleanup state незалежно від Control Plane |
| Cache платформи | **Без Redis**; bounded in-memory cache | Немає доведеного distributed-cache requirement |
| Messaging платформи | **Без RabbitMQ** | PostgreSQL jobs + typed calls достатні |
| Agent transport | gRPC/HTTP2; TLS/mTLS remote | Typed command/receipt/heartbeat stream |
| UI live | SignalR | Status/events без власного socket protocol |
| Runtime | Docker Engine/Compose + managed native process profile | Target може бути container або звичайним процесом; власна інфраструктура незалежна |
| TCP faults | Toxiproxy pinned version | Reuse перевіреного network fault backend |
| HTTP faults | ASP.NET Core/YARP fault route handler | Protocol-correct 500/429/timeouts |
| Telemetry | OTel SDKs/agents + Collector Contrib | Polyglot traces/metrics normalization |
| Telemetry storage | Prometheus + Jaeger | Готові metric/trace query backends |
| Source/config analysis | YAML/JSON/XML readers; optional narrow Roslyn rules після ядра | Надійний MVP замість семантики всіх мов |
| Tree-sitter | Після MVP | Extensible syntax patterns при доведеній користі |
| .NET Aspire | **Optional developer AppHost, після стабільного Compose** | Зручний запуск dependencies/platform для автора; не Seism runtime requirement |
| AI | Evidence contract + template provider; 1 optional provider | Пояснення без залежності correctness від LLM |
| Tests | xUnit, Testcontainers, integration/fault recovery tests; UI smoke | Реальні checks coordinator/agent/proxy/state |
| CI | Один Linux Docker job + CLI + artifacts | Repeatable resilience regression suite |

.NET 10 — чинний LTS, підтримуваний до листопада 2028; .NET 8/9 завершують підтримку в листопаді 2026, тому для нового проєкту не обирати їх. Exact SDK/package versions pin на початку реалізації й оновлювати security patches. [Official .NET policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).

Тестована БД не зобов’язана бути PostgreSQL 18 чи взагалі існувати; цей вибір стосується storage самої платформи. Аналогічно Redis/RabbitMQ в demo не є dependencies Control Plane.

```text
Seism/
  Seism.sln
  src/
    Seism.Domain/              # graph, evidence, plans, predicates
    Seism.Application/         # use cases, coordinator, risk/report logic
    Seism.Infrastructure/      # EF, queries, discovery, built-in adapters
      Discovery/
      Telemetry/
      Persistence/
      Adapters/
    Seism.Contracts/           # agent protocol/DTOs, versioned schemas
    Seism.Api/                 # REST, auth, SignalR, hosted jobs
    Seism.Agent/               # privileged execution, journal, watchdog
    Seism.Cli/                 # thin API client
    Seism.Web/                 # React application
  tests/
    Seism.UnitTests/
    Seism.IntegrationTests/
    Seism.AgentSafetyTests/
    Seism.EndToEndTests/
    fixtures/                    # labelled Compose/config examples
  demo/
    minimal/
    polyglot/
    workloads/
    ground-truth/
  deploy/
    compose/                     # platform and isolated demo configs
    collector/
    prometheus/
  docs/
    design/
    adr/
    threat-model/
    compatibility/
    evaluation/
  scripts/                       # bounded dev/evaluation helpers
```

Не створювати project на кожен namespace. Domain не залежить від Docker/ORM/LLM. Application залежить від interfaces; Infrastructure реалізує їх. Agent використовує contracts/domain і власний мінімальний execution stack, не тягне web UI/весь analyzer.

Список runtime components: два власних основних executable (Api, Agent), CLI за потреби; UI static assets. Готова інфраструктура: PostgreSQL, Collector, Prometheus, Jaeger, Toxiproxy; HTTP fault proxy може хоститися в agent-side окремому контейнері з тими самими C# assemblies. Це infrastructure/deployment components, а не microservice architecture бізнес-ядра. За дефіциту RAM Jaeger/Prometheus мають bounded retention, demo services — memory limits.

## 35. Складність, ризики й перший technical spike

| Модуль | Складність 1–10 | Головний ризик / що спростити |
|---|---:|---|
| Compose/Docker discovery | 4 | aliases/config resolution; підтримуваний subset явно |
| Four ecosystem detection | 4 | Framework/version edge cases; не обіцяти full source semantics |
| Identity fusion/confidence | 8 | Хибне злиття resources; prototyping першим |
| Deep polyglot source analysis | 10 | Dynamic frameworks; винести за MVP |
| Graph risk/recommendations | 6 | Хибна business criticality; explicit flow annotations |
| Fault adapters | 5 | Routing bypass/TLS; controlled proxies і preflight |
| Agent safety/recovery | 9 | Partial apply, host loss, ownership; durable journal рано |
| Managed native processes | 8 | PID reuse/process trees/supervisor/OS differences; тільки owned launches у MVP |
| OTel normalization | 8 | SDK/semantic differences, sampling, late data; pin compatibility |
| Blast radius/attribution | 9 | Correlation≠cause; evidence tiers + repeated control runs |
| Web graph/live UI | 6 | Scope UI; read-only graph спочатку |
| Multi-fault timeline | 9 | Conflicts і cleanup; після MVP |
| Optional AI report | 4 для demo, 8 для достовірності | Hallucinations/privacy; evidence-only, без execution |
| CI packaging | 5 | Docker privileges/cleanup; один supported runner |
| Academic evaluation | 7 | Немає ground truth; dataset до tuning |

Найбільші ризики: неуніфіковані identities; недоступна instrumentation; proxy, який не перехоплює pooled connections; відмова cleanup; demo overscope; некоректна causal claim; недостатньо часу на повторювані вимірювання. Окремий продуктовий ризик — команди не захочуть налаштовувати OTel і proxy заради кількох тестів.

**Перший spike: 5–7 робочих днів, без production-grade UI.** Це план прототипу, він ще не запущений.

1. Підняти Compose: API A → API B → Redis, API B → PostgreSQL; Toxiproxy routes, Collector, Prometheus, Jaeger. За потреби API A .NET, API B Python, щоб одразу перевірити polyglot boundary.
2. C# console discovery: Compose + Docker inspect → stable logical/container nodes; не робити source parser.
3. Під фіксованим load підтвердити A→B→Redis trace interactions, service identities, DB/client metadata і бізнес-успіх.
4. Уставити Redis downstream latency 2000 ms на одному route на 30 s. Зберегти restore intent до API call.
5. Порівняти baseline/fault/recovery: latency/errors на B і A, probe target, unknown coverage.
6. Видалити тільки owned toxic, перевірити route і business recovery.
7. Повторити з Control Plane disconnect, agent restart, repeated restore; зняти watchdog timing.
8. Додати resilient variant B з bounded timeout/fallback і показати різницю outcome при тому самому fault.

Spike exit criteria: resource identity mapping без ручної правки коду; керований route підтверджений; trace evidence доступний у window; fault effect відрізняється від baseline; cleanup після доступного-agent recovery; verdict відрізняє fragile/resilient; missing telemetry дає Inconclusive. Потрібні виміряні timings/coverage й короткий go/no-go висновок.

Другий обов’язковий spike для вимоги Docker-optional target: Agent на Windows запускає власний .NET demo process без Dockerfile/Compose, фіксує identity/health/telemetry, робить дозволений stop/restart і перевіряє unrelated process isolation. Native supervisor/crash cleanup перевірити до заяв про bounded recovery; terminal-only mode не еквівалент Docker supervised profile. План/критерії — non-docker-support.md. Початкові 5–7 днів стосувалися Compose slice; додатковий native spike потребує переоцінки часу після перших результатів.

Якщо traces не зшиваються — спочатку виправити identity/propagation, не додавати AI. Якщо fault bypassed — спростити route і конфігурацію; не заявляти прозору ін’єкцію. Якщо cleanup нестійкий — зупинити розширення fault catalog. Якщо наявної telemetry недостатньо для credible observed radius — звузити обіцянку до metric/trace-supported impact report.

## 36. Roadmap, готовність і формулювання для диплома

### План на шість місяців

| Період | Результат | Gate |
|---|---|---|
| Тижні 1–2 | Setup, Compose і native managed-process spikes, threat model, supported matrix | Відомі technical risks/identity/route/recovery; перепланувати за evidence |
| Тижні 3–4 | Domain, PostgreSQL schema, Compose і explicit launch discovery, manual mappings | Labelled topology fixture відтворюється |
| Тижні 5–8 | Agent, journal/watchdog, supported supervisors, Toxiproxy, single-run coordinator | Disconnect/restart/dedup safety checks per runtime profile |
| Тижні 9–12 | OTel queries, identity fusion, business assertions, graph UI | Fragile/resilient результати відрізняються evidence |
| Тижні 13–16 | Recommendation rules, observed impact/drift, report, full small polyglot demo | Незалежний ground truth і usable end-to-end workflow |
| Тижні 17–20 | CI/CLI, benchmark/ablation, security hardening, docs | Дані evaluation відтворюються з pinned versions |
| Тижні 21–24 | Аналіз результатів, дипломний текст, стабілізація, demo rehearsal | Feature freeze; тільки fixes, reserve і перевірка висновків |

Чотиримісячна версія: minimal graph UI, .NET+Python demo core; Java/Node manifest fixtures, source rules та AI прибрати; один backend telemetry profile; найбільше часу зберегти на safety/evaluation. Якщо чотири runtime languages обов’язкові для захисту — взяти шестимісячний план і мінімальний бізнес-код у кожній.

### Після диплома

| Етап | Scope | Умова переходу |
|---|---|---|
| MVP / диплом | Compose, evidence fusion, single faults, verified cleanup, comparison report | Acceptance/evaluation нижче |
| v1 | Реальні pilot repos, remote Linux agents, team auth, Aspire import, sequential scenarios, optional AI explanations | Повторне використання пілотами |
| v2 | K8s adapter, broader parsers/tech templates, gRPC, controlled network/DNS faults, CI policies | Доведена потреба і safety model |
| v3 | Managed collaboration/governance, advanced async/multi-fault analysis, larger-scale telemetry | Попит/ресурси команди; production support окремо сертифікується/перевіряється |

Не планувати enterprise production safety чи SaaS як неминучий етап. Якщо local tool має попит, він може залишатися корисним open-source developer product.

### Критерії готовності дипломного проєкту

1. Публічно описані scope, supported versions, невідомі випадки й compatibility matrix.
2. Працює local install і щонайменше три labelled topologies, включно без БД; є Compose scenario та мінімальний managed-process target без Docker. Чотири runtime languages бажані за шестимісячного scope, остаточний обсяг переглядається після native spike.
3. Graph розділяє logical/deployment resources, містить provenance, manual mappings, configured/observed/unknown states.
4. Детермінований recommendation engine формує runnable tests лише за доступних capabilities і пояснює ranking.
5. Є stop/start, scoped latency/unavailable, controlled HTTP error experiment із measurable hypothesis.
6. Abort/timeout/control disconnect/restart не лишають owned fault artifacts у перевірених умовах; cleanup failures видимі й не дають Passed.
7. Є baseline/fault/recovery, бізнес-assertions, telemetry completeness і Inconclusive за недостатніх даних.
8. Report порівнює predicted/observed impact, показує trace/metric evidence і не видає correlation за доведену причинність.
9. Fragile/resilient variants дають очікувано різні результати; визначення ground truth незалежне від detector.
10. Evaluation містить detection/discovery metrics, timing, cleanup trials, overhead ablation, false positives/unknowns і чесний аналіз обмежень.
11. Один CI workflow відтворює experiment suite, exports artifacts і перевіряє cleanup.
12. Є threat model, audit, no arbitrary shell, production/unknown lock і documented recovery procedure.
13. Дипломний текст, demo сценарій та конфігурації дозволяють повторити результати. AI — optional, не gate готовності.

### Формальна тема українською

**«Метод і програмна платформа архітектурно-орієнтованого тестування відмовостійкості гетерогенних програмних систем на основі графа залежностей та телеметрії»**.

Якщо кафедра вимагає суто прикладне формулювання: **«Розроблення програмної платформи аналізу архітектури та контрольованого тестування відмовостійкості гетерогенних програмних систем»**. Слово «метод» у першому варіанті доречне лише якщо описано і експериментально оцінено власну процедуру fusion/recommendation/impact comparison, а не просто інтегровано інструменти.

### Короткий опис для керівника

У роботі пропонується розробити платформу на C#/.NET для аналізу архітектури й контрольованого тестування відмовостійкості гетерогенних програмних систем. Платформа поєднуватиме deployment/launch конфігурацію та дані OpenTelemetry в єдиний граф ресурсів і залежностей із зазначенням походження та достовірності інформації. На основі графа, виявлених технологій і визначених користувачем критичних бізнес-процесів система рекомендуватиме релевантні експерименти, виконуватиме обмежені в часі ін’єкції відмов і перевірятиме відновлення. Експериментальна частина охоплюватиме точність виявлення залежностей, порівняння прогнозованої та спостереженої зони впливу, надійність очищення ін’єкцій і накладні витрати telemetry. Прототип матиме Docker Compose і мінімальний managed local process profiles: Docker не є обов’язковим для тестованого проєкту. Працездатність демонструватиметься на сервісах різними мовами програмування, без вимоги Kubernetes.

### Чому тема варта диплома

Тут є алгоритмічна частина (identity resolution, fusion evidence, graph traversal/risk, impact comparison), системна частина (privileged execution, state machine, recovery), інструментальна частина (polyglot telemetry) та вимірюваний експеримент. Це дозволяє оцінити не лише факт запуску програми, а точність і межі методу.

Відмінність від готових chaos tools слід формулювати вузько: **досліджуваний local Compose workflow поєднує конфігураційні та runtime докази, пропонує сумісні з архітектурою й доступними адаптерами перевірки та зіставляє передбачений вплив із підтвердженою telemetry деградацією**. Аналоги вже вміють discovery, scenarios, probes і reliability reporting; перевагу Seism ще треба показати через менший час налаштування, зрозумілішу provenance або точніший результат на підтримуваному класі систем.

Рекомендований порядок реалізації: **спочатку evidence→fault→measurement→verified cleanup, потім graph UX і recommendations, далі ширина підтримки; AI — після надійного детермінованого ядра**.
