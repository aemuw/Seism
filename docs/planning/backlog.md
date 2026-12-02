# Backlog

Оновлено: 2026-12-02. Позначення: `[x]` фактично зроблено; `[ ]` ще не зроблено. Це початковий work breakdown, не дозвіл автономно реалізувати весь список.

## P0 — контекст і середовище

- [x] Перенести повний дизайн, додати пізніші уточнення, name Seism, handoff і collaboration rules.
- [x] Зафіксувати перевірений tool inventory, не встановлюючи software.
- [x] Власник створив GitHub repository; URL https://github.com/aemuw/Seism відомий.
- [x] Власник надав вивід перевірки .NET 10 SDK 10.0.403.
- [x] Локальний Git ініціалізовано власником; перевірено origin і tracking `main...origin/main`.
- [x] Перевірено опублікований вміст GitHub 2026-12-02: `main` = `cffb808`, збігається з локальною копією.
- [ ] Додано методички/фактичний deadline або зафіксовано їх відсутність.

## P1 — довести вертикальний цикл

- [x] Підготувати повну карту E00–E18 з milestones/gates і навчальними темами: development-roadmap.md.
- [x] Console template Seism.Discovery.Spike створено власником; Hello World успішний за його підтвердженням.
- [x] Root-only manifest scanner реалізовано власником; valid C# folder/missing argument/nonexistent folder дали очікуваний output за його перевірками.
- [x] Scanner code і roadmap/docs committed власником, він підтвердив push; local branch tracking перевірено. PR/merge поки не робимо.
- [x] No-manifest E01 і чотири regression outputs після refactor підтверджено власником.
- [x] E02: TechnologyFinding/DiscoveryScanner, CLI/output окремо; mismatch type виправлено, refactor працює за manual runs власника.
- [x] Refactor committed у c863670; mixed-root fixture створена, власник підтвердив усі три JS/TS/Python/JVM hints.
- [x] Fixture committed у 4bbc21c; --json реалізовано в Program.cs, власник підтвердив normal/JSON/empty сценарії коротким повідомленням.
- [x] Власник підтвердив JSON capture/external parse; JSON feature committed у 5c1caa5.
- [x] Recursive discovery/ScanOptions реалізовані власником; nested/exclusion/mixed-root запуск коротко підтверджений після виправлення file location. Це manual confirmation, не повна limit/cancel verification.
- [x] Створено xUnit project із 5 recursion/limit/cancel regression tests; власник коротко підтвердив успішний запуск, test output помічником не перевірений.
- [ ] Explicit invalid-flag/exit-code та traversal limit/cancel checks.
- [ ] Невеликий погоджений spike plan: files, commands, expected outputs, no enterprise scaffold.
- [x] Tiny HTTP spike: стаб → DemoApi → Runner, baseline/fault/recovery/cleanup (без Docker, без OTel, відмова всередині стабу).
- [ ] Docker/Compose demo з керованим route, OTel identity, baseline/fault/recovery.
- [ ] Redis latency 2000 ms: effect receipt, actual metric/trace evidence, owned restore.
- [ ] Fragile/resilient variant дає різний business outcome за однакового fault/workload.
- [ ] Native managed .NET process без target Compose/Dockerfile: start/identity/health, stop/restart, unrelated processes untouched.
- [ ] Supervisor/Agent crash recovery native profile виміряно, unsupported terminal-only behavior пояснено.
- [ ] Missing telemetry → Inconclusive/abort; Control Plane disconnect → cleanup за lease.

- [ ] Тонкий наскрізний зріз (D030): CLI → Core → Agent → одна відмова → JSON-звіт, без PostgreSQL і UI.

## P2 — мінімальний продукт

- [ ] Versioned unified resource/dependency/evidence model і snapshots.
- [ ] Compose/config/ecosystem manifest readers + explicit local launch manifest.
- [ ] Identity normalization env/session/service/instance, alias/proxy mapping, conflicts видимі.
- [ ] Capability-aware adapters: Docker, LocalProcess, TCP proxy, HTTP fault route.
- [ ] Persisted experiment definitions/runs/actions, journal, dedup/fencing, startup recovery.
- [ ] Telemetry query adapters + exact workload assertions, min samples/freshness.
- [ ] Reverse reachability/SCC/fan-in; rule recommendations із prerequisites/evidence.
- [ ] Simple graph/live UI, report JSON/Markdown/HTML; unknown не зелений.
- [ ] Predicted/observed comparison single fault і runtime-only dependency annotation.

## P3 — дипломне підтвердження

- [ ] Ground truth незалежний від detector, held-out configs, fragile/resilient controls.
- [ ] Discovery precision/recall, prediction/detector quality, unknown coverage.
- [ ] Execution/cleanup timings, crash/duplicate/conflict tests, repeatable trials.
- [ ] Telemetry/proxy overhead ablation з однаковим load/hardware.
- [ ] Один CLI/CI workflow з artifacts і cleanup verification.
- [ ] Supported matrix, threat model, known limitations, final results і supervisor description.

## P4 — розширення за резерву

- [ ] Вузькі Roslyn rules — рекомендований перший кандидат.
- [ ] Kubernetes manifest discovery, далі один scoped execution fault.
- [ ] Scoped DNS або Linux packet loss на supported profile.
- [ ] Kafka detection/broker outage/lag; partition semantics окремо.
- [ ] Sequential scenario designer, потім concurrent two-fault case.
- [ ] AI explanation із evidence IDs, no-AI fallback.

Жоден пункт P4 не стає обов’язковим лише через згадку в обговоренні. Production execution, unrestricted host process management і deep semantic analysis всіх мов не входять до цього backlog MVP.
