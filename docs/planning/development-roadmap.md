# Seism — повна дорожня карта розробки

Оновлено: 2026-11-04. Версія 1.0. Статус: рекомендована робоча послідовність; product capabilities не вважаються реалізованими через наявність цього плану.

**Мета:** пройти від console template до зрозумілої власнику, відтворюваної платформи аналізу архітектури та контрольованого тестування відмовостійкості й підготувати доказову дипломну роботу.

**Архітектура:** C#/.NET modular monolith Control Plane + окремий Agent; PostgreSQL для control data/graph, SQLite agent journal, готові telemetry/proxy backends. Docker/Compose і managed native process — execution profiles; Docker не обов’язковий для target. Web UI використовує перевірені backend capabilities.

**Стек:** .NET 10, ASP.NET Core, React/TypeScript/React Flow, SignalR, PostgreSQL/EF Core, SQLite, OpenTelemetry/Collector/Prometheus/Jaeger, Docker API, managed process API, TCP/HTTP proxies. Exact packages/versions вибираємо на відповідному етапі; не встановлюємо все одразу.

**Дизайн:** [технічна специфікація](../design/technical-design-uk.md), [native profile](../design/non-docker-support.md), [контекст](../context/project-context.md), [decision log](../decisions/decision-log.md). Це загальна карта; детальні implementation plans з exact interfaces/code/tests готуємо для найближчого етапу після перевірки dependencies. Не вгадуємо contracts на пів року вперед.

## 1. Як користуватися картою

Кожний етап має мету, роботи, навчальні теми, результат і gate. **Gate** — контрольна точка з доказом готовності, а не формальне «написано файл».

- `[x]` — зроблено у вказаному scope, з відомим підтвердженням.
- `[ ]` — ще не зроблено/не перевірено.
- **Основний scope** — робочий дипломний прототип.
- **Резерв** — можливості після ядра за наявності часу.
- **Після диплома** — окреме продуктове продовження.

Нова вимога власника → фактичний code/test state → decision log/current-state → roadmap → старі estimates. Карта не є дозволом автоматично реалізувати весь список; працюємо поетапно з поясненнями. Не оцінюємо готовність відсотком створених файлів: складність етапів різна.

## 2. Де ми зараз

- [x] Назва Seism, дизайн, transferable docs і робочі правила.
- [x] Git/IDE, .NET SDK 10.0.403 підтверджений власником.
- [x] GitHub aemuw/Seism, local origin; гілка `first-discovery-spike`.
- [x] `spikes/Seism.Discovery.Spike` на net10.0, template Program.cs; власник підтвердив `Hello, World!`.
- [x] Root-only scanner реалізовано, E01 code committed; після E02 refactor власник підтвердив valid C# folder, missing argument, nonexistent root і no-manifest outputs.
- [x] TechnologyFinding/DiscoveryScanner відділено від Program.cs; compile mismatch виправлено власником. Refactor commit і mixed-root fixture — наступні; інші ecosystem rules/exit codes запуском ще не перевірені.
- [ ] Live targets, telemetry, graph, Agent, faults, web UI — ще немає.

**Поточне місце: E02, структурований scanner і підготовка mixed-root fixture.** Цей console spike не є Agent і ще не виконує chaos tests.

## 3. Фінальний користувацький цикл

```text
Підключити project і test environment
 → знайти config/runtime facts
 → перевірити graph, evidence і unknowns
 → обрати experiment + workload + measurable hypothesis
 → baseline → bounded fault → observations
 → remove owned effect → verify recovery
 → verdict + predicted/observed impact report
```

Цикл має працювати для Compose target і хоча б одного managed target без Docker. Docker для інфраструктури Seism не є вимогою containerize target.

## 4. Контрольні результати

| Milestone | Що реально можна показати | Етапи |
|---|---|---|
| M0: середовище | Console project запускається | E00, базова частина є |
| M1: discovery | CLI знаходить manifests і пояснює evidence | E01–E02 |
| M2: viability | Actual fault/observe/restore і managed-process proof | E03 |
| M3: foundation | Core/API/storage та Agent із recovery | E04–E07 |
| M4: architecture | Config/runtime graph із identity/provenance | E08–E09 |
| M5: resilience cycle | Workload, hypothesis, single fault, cleanup, verdict | E10 |
| M6: analysis | Recommendations, impact comparison, drift | E11–E12 |
| M7: usable product | Browser workflow, report, polyglot demo, CI | E13–E15 |
| M8: диплом | Вимірювання, limitations, стабільний прототип, захист | E16–E18 |

Milestones не є мікросервісами. На кожному залишаємо працездатний стан і осмислений commit після завершення поведінки.

## 5. Незмінні обмеження

1. Ядро переважно C#/.NET; target languages не обмежені .NET.
2. Docker дозволений, але не mandatory для target; managed native profile перевіряється окремо.
3. Explicit Dev/Test allowlist; Production/Unknown injection locked.
4. Немає unrestricted shell, random host kill, destructive DB/cache actions або global proxy reset.
5. AI optional: facts/safety/verdict deterministic; проєкт працює без LLM.
6. Redis/RabbitMQ не додаються до backend Seism без потреби; у demo це target dependencies.
7. Present/configured/observed/verified — різні статуси; unknown не означає healthy/Passed.
8. Власник навчається під час роботи; готовий код дається невеликими зрозумілими частинами.
9. Branch names за задачею без префікса інструмента. Спосіб execution не змінюємо самовільно.
10. Spike не переносять у core сліпо: переносимо перевірений підхід, за потреби переписуємо.

## 6. Ризики, які перевіряємо рано

| Input/failure | Очікувана поведінка | Етап |
|---|---|---|
| Invalid/denied path, symlink, generated directory | Read-only error/skip, bounded scope | E01–E02 |
| PID reuse/container recreate/чужий target | Не mutate чужу instance; conflict visible | E03, E06–E07 |
| Proxy bypass/старе direct connection | Fault unavailable до підтвердження route | E03, E10 |
| Stale telemetry/zero workload | No false Passed; abort/lease expiry | E03, E08, E10 |
| Partial apply/replay/agent crash | Reconcile owned effects, report cleanup окремо | E03, E06, E10, E15 |

## E00. Середовище й робочий процес

**Статус:** базову частину виконано. Docker daemon/telemetry dependencies ще не перевірені.

**Робимо:** workspace/repo/docs, SDK, terminal, console template і branch; пояснюємо Git vs GitHub, commit vs push, SDK vs runtime, project vs solution, build vs run.

**Результат/gate:** власник запускає console project і знає, де Program.cs. Це підтверджено його повідомленням.

**Не робимо:** весь solution, 20 projects, database migrations і frontend scaffold одразу.

## E01. Перший scanner: явний шлях і manifests у корені

**Мета:** отримати першу корисну read-only поведінку.

**Файли:** існуючий `spikes/Seism.Discovery.Spike/Program.cs`; нові packages не потрібні.

- [x] Один directory argument і usage реалізовані; missing-argument output перевірено власником, exit code ще не виміряно.
- [x] Існування/full path і filesystem error handling реалізовані; nonexistent-root output підтверджено.
- [x] Filenames тільки в корені, без recursion/source execution — підтверджено читанням коду.
- [x] Filename rules для `.csproj`, `package.json`, Python/JVM manifests реалізовані; запуском підтверджено лише C# case.
- [x] Technology hint + evidence filename виводяться для знайденого `.csproj`.
- [x] No-manifest branch перевірена власником запуском на repository root після refactor.

**Вивчаємо:** args, типи/змінні, conditions/loops, file API, exceptions, exit codes, top-level statements.

**Gate:** scan папки console project знаходить `.csproj`; repository root не шукає його у вкладених папках до появи recursion. Немає crash на звичайному неправильному input.

**Межа:** filenames — hints, не доказ runtime dependency; graph/DB/faults ще відсутні.

## E02. Структурований discovery і безпечний обхід

**Мета:** відокремити сканування від друку й навчитися працювати з кількома підпроєктами.

**Планові файли spike:** `DiscoveryScanner.cs`, `TechnologyFinding.cs`, `ScanOptions.cs`; fixtures у відповідній test directory. Остаточні signatures визначимо за результатом E01.

- [ ] Scanner повертає findings/warnings/coverage; Console — окремий output.
- [ ] Bounded recursive traversal для monorepo/multiple services.
- [ ] Exclusions `.git`, `bin`, `obj`, `node_modules`, `.venv`; не йти links за root.
- [ ] Max depth/files/time, cancellation; denied subfolder не губиться мовчки.
- [ ] Read supported JSON/XML/text manifests без npm/MSBuild/Maven/import execution.
- [ ] Кілька framework/client signatures; package presence залишається hint.
- [ ] Relative evidence path, detector version, deterministic ordering, dedup і JSON output.
- [ ] Meaningful checks: mixed fixture, malformed manifest, excluded directory, repeat scan.

**Вивчаємо:** classes/records, collections, functions, serialization, responsibility boundaries і тести стабільної поведінки.

**Gate:** mixed fixture дає очікувані findings, corrupt file — warning, жоден build script не виконується. Не розширюємо parser catalog нескінченно перед E03.

## E03. Ранні spikes: справжня відмова й target без Docker

**Мета:** довести найризиковіше до великої розробки. Це два tiny experiments, не готова платформа.

**Slice A — network/telemetry:**

- [ ] Tiny API/consumer → Redis або HTTP stub через proxy; fixed workload.
- [ ] OTel дає service/session identity та interaction; зібрано baseline.
- [ ] 2000 ms latency на 30 s для одного route; effect verified.
- [ ] Business success/latency і failing path; remove only owned rule, verify business recovery.
- [ ] Missing telemetry case і fragile/resilient variants за однакового load.

**Slice B — native managed process:**

- [ ] Agent prototype на host запускає власний .NET target за explicit launch profile.
- [ ] Instance identity/health/telemetry і scoped stop/restart.
- [ ] Unrelated process не зачіпається; PID/ownership conflict strategy.
- [ ] Supervisor/journal recovery після Agent termination; Windows profile окремо від Docker.

**Вивчаємо:** server/request/process, proxy, trace/metric, timeout/fallback, ownership і supervision.

**Gate:** виміряні fault/observe/restore і limitations у future `docs/evaluation/` evidence notes. Якщо route/telemetry/cleanup не працюють, виправляємо або звужуємо scope. Terminal-only Agent не називаємо crash-safe. Строки переплановуємо за фактом spike.

## E04. Основний solution і domain model

**Мета:** перенести перевірені concepts у maintainable core.

**Планова структура:** `src/Seism.Domain`, `Seism.Application`, `Seism.Infrastructure`, `Seism.Contracts`, `Seism.Api`, `Seism.Agent`; Web/CLI і tests за потреби. Не scaffold усе одним кроком.

- [ ] Pin перевірений SDK у `global.json`, узгодити package versions.
- [ ] Мінімальні projects/references і dependency direction.
- [ ] Resource/Dependency/Evidence/Snapshot/ExperimentDefinition/Run/outcomes.
- [ ] Logical service окремий від container/process instance; technology/roles окремі від kind.
- [ ] Interfaces discovery/capabilities/fault/observation; не один giant adapter.
- [ ] Validation/error contracts і перенесення маленького detector з meaningful tests.

**Вивчаємо:** OOP, interfaces/composition, immutable data, DI, domain vs infrastructure.

**Gate:** build/tests і один use case без UI; Domain не залежить від Docker/EF/LLM.

## E05. Control Plane API і persistence

**Мета:** зберігати projects/environments/snapshots і керувати ними через API.

- [ ] ASP.NET Core app, health/OpenAPI, structured errors.
- [ ] Local owner auth/authorization та loopback/Origin boundaries від першого runnable API.
- [ ] Projects/environments, classification, runtime profile і allowlist configuration.
- [ ] PostgreSQL/EF Core/Npgsql, перші потрібні migrations; не всі tables наперед.
- [ ] Immutable graph snapshots/evidence, transactions і same-snapshot constraints.
- [ ] Versioned definitions, durable run IDs/status незалежно від browser.

**Вивчаємо:** HTTP methods/status/routes, DTOs, ORM/migrations, transactions/FK/indexes, authentication vs authorization.

**Gate:** data переживає API restart; invalid input/unauthorized access мають визначений outcome. Redis/RabbitMQ backend не потрібні.

## E06. Agent, команди й відновлення

**Мета:** відділити привілейовані actions і зберегти cleanup після збоїв.

- [ ] Worker, enrollment/credentials/environment binding; typed command channel.
- [ ] Prepare/Apply/Restore/Verify/Cancel/Inventory, no arbitrary remote shell.
- [ ] Action ID/expiry/dedup/lease/fencing/receipts.
- [ ] Local allowlist і parameter limits незалежно від API.
- [ ] SQLite restore intent до mutation, partial-apply reconciliation/startup cleanup.
- [ ] Watchdog незалежний від Control Plane; supported external supervisor per profile.
- [ ] Heartbeat/deadline loss, separate cleanup token, one mutating run/environment.
- [ ] Repeated commands, expired lease, interrupted response, crash/restart/failed restore checks.

**Вивчаємо:** process boundary/streaming, background work, durable state, idempotency, concurrency, privilege.

**Gate:** owned effects не губляться в supported cases, cleanup error visible. Safety будується тут, а не додається наприкінці.

## E07. Два runtime profiles та infrastructure discovery

**Мета:** targets у контейнерах і звичайні processes мають спільну capability model.

- [ ] Compose/config + Docker inventory/labels/aliases/instances; `depends_on` не підміняє calls.
- [ ] Opt-in containers/exact IDs/stop-start; platform infrastructure excluded.
- [ ] Reviewed route override для container profile без hidden base source rewrite.
- [ ] `seism.yaml`: executable/argument vector/working directory/health/allowed faults для native.
- [ ] Native Agent на відповідному host, PID+creation time+session, owned process tree.
- [ ] Native supervisor readiness; unmanaged processes — observation/proxy scope, не arbitrary kill.
- [ ] Capabilities показують available/unavailable і причину, а не universal Start button.

**Вивчаємо:** container vs process, network/port, deployment identity, OS APIs, allowlists/process trees.

**Gate:** один managed target працює без Dockerfile/Compose; Docker для platform infra не плутається з target requirement.

## E08. Telemetry й достовірне вимірювання

**Мета:** observations, на які можна спирати verdict.

- [ ] Instrumentation/OTel Collector → Jaeger traces і Prometheus metrics.
- [ ] Environment/session/service/instance/run binding, query adapters і conventions pin.
- [ ] Business/request counts, duration histograms, offered/achieved workload.
- [ ] Process/container resource metrics із визначеним scope; DB/cache exporters optional явно.
- [ ] Freshness/min samples, late data/loss/skew і bounded ingestion grace.
- [ ] Baseline/fault/recovery, exact business assertions, no cross-session mixing.
- [ ] Client retry attempts не видаються за user requests; P95 не усереднюється з P95.

**Вивчаємо:** logs/metrics/traces, spans/context, counter/histogram/percentile, sampling/cardinality і measurement bias.

**Gate:** відома request trace і metric series належать правильному flow/session; zero traffic/stale channel не дають Passed.

## E09. Unified graph, identity і confidence

**Мета:** об’єднати config/launch/runtime evidence без втрати походження.

- [ ] Normalize aliases/endpoints/proxy routes і instance mappings.
- [ ] Resource/dependency relations та sync/async semantics; socket не доводить writes.
- [ ] Evidence families/correlation keys/dedup/freshness/conflicts.
- [ ] Heuristic score і configured/observed/asserted/unknown categories.
- [ ] Manual mappings/critical flows, immutable snapshots, in-memory adjacency.
- [ ] Labelled tests для false merges/runtime-only edges/stale config.

**Вивчаємо:** directed graphs, identity vs name, normalization/provenance, confidence vs probability.

**Gate:** кілька evidence не створюють дублікати dependency; однаковий IP не зливає різні services; кожне твердження пояснюється.

## E10. Experiment engine й мінімальні faults

**Мета:** автоматичний repeatable single-fault цикл.

- [ ] Versioned definition і resolved plan: target/fault/units/workload/hypothesis/abort/rollback.
- [ ] Capability/policy/route/observation preflight і review summary.
- [ ] Persistent coordinator states Queued→Baselining→Injecting→Restoring→Analyzing→Finished.
- [ ] Workload baseline, Apply/Observe, owned Restore, component/business recovery, verdict.
- [ ] Abort threshold/stale channel/lease/deadline, audit/receipts.
- [ ] Owned container/process stop-start, route latency/unavailable, HTTP 500/429/timeout.
- [ ] PostgreSQL/Redis templates/probes делегують runtime/proxy adapters.
- [ ] Execution outcome/hypothesis verdict/recovery state окремі; failure/zero samples/conflicts визначені.

**Вивчаємо:** state machine/orchestration, jobs, cancellation, predicates/assertions, timeout/retry semantics.

**Gate:** fragile і resilient variants мають різний обґрунтований outcome; failed injection не звинувачує target, failed cleanup не приховується. Concurrent scheduler поки не потрібен.

## E11. Risk analysis і recommendations без AI

**Мета:** відповісти «що тестувати наступним і чому?».

- [ ] Critical business flows/user importance, reverse reachability, fan-in/shared dependencies/SCC.
- [ ] SPOF candidates із replica/failure-domain uncertainty.
- [ ] Template eligibility: technology/protocol/OS/route/permissions/observations.
- [ ] Ranking factors impact/shared use/coverage/history/missing evidence, reason breakdown.
- [ ] Recommendation містить prerequisites/evidence, unsupported action unavailable.

**Вивчаємо:** graph algorithms/heuristics, explainability, coverage, risk vs detected defect.

**Gate:** ranking на labelled graph пояснюється; no fallback detected не означає categorical absence.

## E12. Blast radius і architecture drift

**Мета:** вимірювана відмінність beyond fault execution.

- [ ] Freeze predicted candidate impact із route/whole-node scope.
- [ ] Observed degradation порівнює baseline з fault при достатніх samples/сумісному load.
- [ ] Direct/trace-supported/metric-correlated/unobserved evidence tiers.
- [ ] Predicted+degraded/unexpected/predicted-not-degraded/unknown sets.
- [ ] Candidate cascade з evidence; correlation не створює вигадане calls edge.
- [ ] Runtime-only/static-only/version/route/instance drift у сумісних windows.
- [ ] Control/fallback/async cases, prediction та detector evaluation окремо.

**Вивчаємо:** temporal analysis, set comparison, causality limits, precision/recall.

**Gate:** hidden interaction показаний з доказом, fallback flow не позначений down, unobserved не зелений.

## E13. Web UI: один зрозумілий workflow

**Мета:** працюючі backend capabilities доступні через browser.

Тонкий read-only UI skeleton можна почати після E05; повний workflow завершується тут. Спочатку usable screen, не весь frontend одразу.

- [ ] React/TypeScript, API client/auth, loading/error/empty states.
- [ ] Projects/environments/import/scan/coverage/warnings/mappings.
- [ ] Graph logical/deployment views, selected node, technology/evidence/dependencies.
- [ ] Suggestions із reasons/unavailable prerequisites.
- [ ] Fault/hypothesis/abort form, preflight review, Start.
- [ ] Running graph/metrics/actual action timeline/freshness/Stop & Restore.
- [ ] SignalR sequence/resync; browser disconnect не керує safety.
- [ ] Report view, text/icons для unknown і severity, не color-only UX.

**Вивчаємо:** components/state/props, TypeScript types, forms/validation, API calls/realtime, graph visualization.

**Gate:** власник проходить цикл у browser без ручної зміни DB; UI не обходить policy. Concurrent timeline designer тут не потрібен.

## E14. Звіти й polyglot demo

**Мета:** зберегти зрозумілий результат і підтвердити роботу на різних stacks.

- [ ] Versioned report: outcomes/verdict/recovery/windows/counts/impact/evidence/limitations.
- [ ] JSON/Markdown/HTML export і normalized trace evidence до втрати ephemeral storage.
- [ ] Small demo: .NET Gateway, Java Orders, Python Recommendations, Node Notifications, simple frontend.
- [ ] PostgreSQL/Redis/RabbitMQ як target dependencies, Payment local stub без real side effects.
- [ ] Fragile/resilient variants, fixed workload/seed/reset поза measurement window.
- [ ] No-DB/native cases, messaging links і delivery assertions/SLO окремо від Checkout.

**Вивчаємо:** contracts між languages, sync/async/cache/broker behavior, reproducibility і technical reporting.

**Gate:** demo лишається малою, не перетворюється на великий e-commerce; report переживає UI/trace backend restart. Чотири runtime languages бажані, scope переглядаємо завчасно за часом.

## E15. CLI, CI й integration hardening

**Мета:** повторюваність і виявлення регресій.

- [ ] Thin CLI scan/plan/run/report/abort, documented outcomes/exit codes.
- [ ] Один GitHub Actions workflow: build/tests, isolated targets, suite/artifacts/cleanup.
- [ ] Meaningful integration/Testcontainers tests для stateful components; native tests на відповідному runner.
- [ ] Недовіреним forks не видавати privileged socket/secrets; artifacts redacted.
- [ ] Inconclusive/cleanup failure не ховаються за success code.
- [ ] Review auth/Origin/SSRF/parameter bounds/replay/plugin boundary/audit.
- [ ] Reconnect/restart/cancel/conflict/partial apply cases і clean-profile walkthrough.

**Вивчаємо:** pipelines/runners/artifacts, regression, integration/e2e vs unit, permissions/secrets.

**Gate:** повторюваний CI path із verified cleanup. Тести додаємо з модулями від E04, тут не починаємо тестування з нуля. Windows native і Linux container readiness підтверджується окремо.

## E16. Дипломні експерименти

**Мета:** доказова оцінка методу й реалізації.

- [ ] Ground truth до tuning, development/held-out examples розділені.
- [ ] Technology/discovery precision/recall/F1, node/edge quality окремо.
- [ ] Config-only/runtime-only/fused ablation; виграш вимірюємо, не припускаємо.
- [ ] Prediction і observed-detector quality окремо проти ground truth; unknown coverage.
- [ ] Action/cleanup/business recovery timings per profile, repeated/crash trials.
- [ ] Overhead ablation no tooling→telemetry→idle proxy→idle platform; fault effect окремо.
- [ ] Fixed load/hardware/versions, warm-up/repeats/order/uncertainty.
- [ ] Targets із technical-design §33 — planned criteria, не вигадані успішні цифри.
- [ ] Таблиці/графіки/limitations і reproducible configs/results.

**Вивчаємо:** controls/confounders, statistics/percentiles, empirical method, обережне узагальнення.

**Gate:** основні досліди відтворюються; власник може пояснити походження кожного числа й межі методу.

## E17. Стабілізація прототипу

**Мета:** цілісний product, а не розрізнені demos.

- [ ] Feature freeze; blockers/recovery/data correctness попереду нових integrations.
- [ ] Compatibility matrix: detection/discovery/injection/telemetry/source analysis окремо.
- [ ] Known limitations/install/run/cleanup/troubleshooting/manual recovery.
- [ ] Fresh environment walkthrough, memory/retention bounds, sample configs.
- [ ] License/visibility/release tag за рішенням власника після перевірок.

**Вивчаємо:** readiness/release, operational docs, versioning у потрібному обсязі.

**Gate:** install/demo відтворюються, немає заяв про всі мови/ОС/production без evidence.

## E18. Записка, презентація й захист

**Мета:** пояснити проблему, власний внесок, реалізацію й результати.

- [ ] Реальні методички/тема/структура/deadline погоджені з керівником.
- [ ] Аналоги/literature review, reused tools окремо від власного code/method.
- [ ] Unified model/evidence/recommendations/adapters/safety/analysis описані.
- [ ] Реальні evaluation figures/method/limitations, не тільки UI screenshots.
- [ ] Demo script і backup exported evidence, presentation/rehearsal.
- [ ] Власник пояснює architecture/tradeoffs/flows без читання готового тексту.
- [ ] Форматування за кафедрою без підміни джерел/результатів.

Notes/diagrams/method збираємо з E03/E04; E18 — складання й перевірка, не відновлення пів року з пам’яті.

**Gate:** working prototype + пояснюваний внесок + відтворювані результати + вимоги кафедри.

## 7. Обов’язкове ядро, резерв і продовження

| Обов’язкове | Мінімальна демонстрація |
|---|---|
| Discovery | Manifests/config/launch + observed evidence у supported scope |
| Runtime independence | Compose і managed target без Docker |
| Graph | Logical/instance, provenance/mappings/unknowns |
| Experiments | Single fault, workload/hypothesis/abort/owned cleanup |
| Faults | Stop/start, scoped latency/unavailable, HTTP error/timeout |
| Telemetry | Freshness/counts/windows/env binding і meaningful metrics/traces |
| Analysis | Explained recommendations, predicted/observed impact, basic drift |
| UX/output | Browser flow, saved report, один CLI/CI path |
| Evaluation | Ground truth/repeats/controls/overhead/limitations |

**Резерв після стабільного ядра:** вузькі Roslyn rules (перший рекомендований технічний кандидат), optional AI report з evidence/no-AI fallback, K8s discovery→один scoped action, scoped DNS або Linux packet loss, Kafka broker/lag, sequential→concurrent scenarios. Вибираємо одне наступне розширення, не все разом; AI не витісняє safety/evaluation.

**Після диплома:** v1 pilots/setup/remote Linux/team auth/Aspire/sequential scenarios; v2 broader parsers/protocols/K8s/network/async analysis; v3 collaboration/governance/scale за попитом. Production/hostile multi-tenancy — окрема велика safety/operations програма, не UI toggle. Попит перевіряємо пілотами/повторним використанням.

## 8. Орієнтовні шість місяців

Припущення — 24 тижні по 20–25 зосереджених годин, тобто 480–600 годин із навчанням/debugging/docs/evaluation. Це бюджетна рамка, не доведений estimate всього scope. Фактичний deadline/availability ще unknown; переглядаємо план після M1/M2.

| Період | Фокус | Результат |
|---|---|---|
| 1–2 тижні | E00–E03 у вузькому scope | Scanner + network/native viability evidence |
| 3–4 | E04–E05 | Core/API/storage/contracts |
| 5–8 | E06–E07 | Agent safety/recovery, два bounded profiles |
| 9–12 | E08–E10 | Telemetry-bound graph і experiment cycle |
| 13–16 | E11–E14 | Recommendations/impact/UI/report/small demo |
| 17–20 | E15–E16 | CI/hardening і reproducible evaluation |
| 21–24 | E17–E18 | Freeze, записка, rehearsal, резерв |

Етапи перекриваються: security/tests/docs рано, UI skeleton можливий раніше analytics. Якщо E03/E06 довші — скорочуємо optional breadth/visual polish, не cleanup/evidence. За 8–10 год/тиждень чи 4 місяців повний core може не вміститися: завчасно переглядаємо число languages, discovery depth/UI/CI/fault catalog разом із власником/керівником.

## 9. Кожна робоча сесія

1. Один зрозумілий результат «програма вміє …».
2. Пояснення concepts/affected files.
3. Повний код/команди маленької задачі відповідно до прохання власника.
4. Valid і meaningful negative checks; automated tests для core behavior, без framework заради framework для throwaway spike.
5. Розбір output/питань, не накриваємо нерозуміння новими abstractions.
6. Current-state/backlog/relevant design/decisions і meaningful commit після результату.
7. Наступний крок; не push без інструкції.

Examples branches: `first-discovery-spike`, `runtime-viability-spike`, `core-model`, `agent-recovery`, `telemetry-binding`, `architecture-graph`, `experiment-engine`, `impact-analysis`, `web-workflow`, `evaluation`. Не створюємо їх усі наперед.

## 10. Наші найближчі п’ять кроків

1. E01.1: args і directory validation у поточному Program.cs.
2. E01.2: root-only manifest hints із evidence filename; scan власної project folder.
3. E01.3: valid/missing/unknown cases, meaningful перший scanner commit.
4. E02.1: structured finding/scanner vs output, mixed-language fixture.
5. E02.2→E03: bounded recursion у потрібному scope, потім ранній fault/telemetry/recovery spike.

Детальний код наступного кроку даємо після обговорення карти. Product code/branches/commits/push у межах створення цього roadmap не змінюємо.

## 11. Коли зупиняти розширення

- Немає target/route identity → не розширюємо fault catalog.
- Немає fresh measurements → не генеруємо впевнений verdict.
- Нестійкий cleanup → не додаємо concurrency/production.
- Demo поглинає час → спрощуємо business code, не evidence/safety.
- Наближається deadline → прибираємо optional, не чесні results/limitations.
- Graph незрозумілий → повертаємо provenance/пояснення в UX.

Критерій завершення — перевірений end-to-end workflow у заявленому supported scope, зрозумілий власнику. Число integrations саме по собі не є готовністю диплома.
