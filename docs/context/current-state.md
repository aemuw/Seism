# Поточний стан

Оновлено: 2026-11-05. Оновлювати наприкінці змістовного робочого етапу.

## Реально зроблено

- У новій робочій папці створено Seism і документацію для перенесення контексту.
- Повний попередній дизайн перенесено з ChaosLab-technical-design-uk, назву змінено на Seism, пізніші уточнення додано.
- Поруч створено `Дипломна документація/` та `Методичні матеріали/` з описами призначення.
- Є контекст, decision log, roadmap/backlog, setup, GitHub guide, collaboration/maintenance, sources і academic notes.
- Власник встановив .NET SDK 10.0.403 і надав вивід перевірки; SDK 9 залишився поруч.
- Git ініціалізовано власником. Read-only перевірка показала чисту `main`, tracking `origin/main` і origin `https://github.com/aemuw/Seism.git` до поточних правок документації. Вміст remote зараз не перевірявся.
- За новою вимогою скорочено головний README до задуму продукту, назви гілок у правилах/прикладах задаються без префікса інструмента.
- Власник створив console project `spikes/Seism.Discovery.Spike` на net10.0 і замінив template на root-only manifest scanner. Read-only перевірка Program.cs підтвердила args/path checks, filename rules, evidence output та IOException/UnauthorizedAccessException handling. Поточна гілка — `first-discovery-spike`, scanner committed у `5655c30` (`feat: add initial manifest discovery spike`).
- Власник надав output чотирьох перевірок після refactor: valid C# project знайдено, missing argument показує usage, nonexistent folder дає помилку, root Seism дає no-manifest message. Це manual user-reported verification, не automated suite; числові exit codes окремо не виміряні.
- Є `docs/planning/development-roadmap.md`: повна карта E00–E18. Roadmap/docs committed у `b55b244`; власник повідомив про push. Read-only перевірка показала clean `first-discovery-spike...origin/first-discovery-spike` до поточної правки docs. PR/merge поки не робимо за поточною домовленістю.
- E02 refactor внесений власником: TechnologyFinding.cs/DiscoveryScanner.cs створено, Program.cs викликає scanner; mismatch List type виправлено. Refactor committed у `c863670`, local branch tracking без ahead/behind до поточних docs changes.
- Fixture `tests/fixtures/discovery/mixed-root` створена власником: package.json/requirements.txt/pom.xml/README. Після виправлення розташування він надав output трьох hints; fixture committed у `4bbc21c`. Це filename inputs, не running polyglot system.
- Program.cs підтримує `<path> [--json]`: System.Text.Json, camelCase/indented array, human output окремо, errors у stderr. Власник підтвердив normal/JSON/empty cases і успішний external Node JSON.parse після виправлення quoting у Git Bash. JSON feature committed у `5c1caa5`; numeric exit-code checks ще окремо не виконані.
- Власник окремо попросив враховувати async/await у подальшій розробці; правило appropriate async I/O/CancellationToken додано в AGENTS.md і collaboration. Filename-only scanner поки використовує synchronous enumeration API.
- Recursive scanner і ScanOptions тепер у project directory; власник коротко підтвердив успіх попередніх запусків nested/exclusion і mixed-root JSON після виправлення location. Detailed output не наданий; depth/entries/cancel behavior ще не перевірено tests. Root-only scope з цього етапу замінений recursive scope.

- Створено `tests/Seism.Discovery.Spike.Tests` із reference до spike та п'ятьма xUnit regression tests: nested/exclusions, entry limit, depth 0/1, canceled token. Файли перевірено читанням; власник коротко підтвердив успішний запуск. Помічник test runner не запускав, докладного output немає.

## Ще не зроблено

- Є bounded recursive filename discovery spike з JSON output і regression tests. Читання вмісту manifests/framework detection ще не реалізовані. Основний solution, React app, migrations і CI workflow відсутні.
- Fault/telemetry/native recovery spikes ще не виконані; початковий filename scan не є architecture discovery або resilience experiment.
- Поточні зміни README/docs не committed і не pushed цим помічником. Нову гілку в цьому кроці не створено.
- Інші application dependencies ще не встановлювалися в межах роботи помічника.
- Методичок і затверджених кафедрою критеріїв у workspace поки немає; academic requirements не підтверджені.

## Перевірка документації під час перенесення

- У Seism: 19 Markdown-файлів і 2 repository hygiene files; окремо 2 README в сусідніх папках.
- Перевірено 38 локальних Markdown links: missing targets не знайдено.
- У technical-design збережено 36 numbered sections; code fences парні, replacement-character encoding errors не знайдено.
- Незалежний read-only review контексту/рішень/native profile/setup workflow не виявив матеріальних суперечностей; після цього додатково узгоджено Compose-first фрази в повному дизайні.
- Під час початкового перенесення `.git` був відсутній; згодом власник ініціалізував repository у Seism. Software build/tests не запускалися, бо product code ще немає. Число links вище стосується початкового стану docs.

## Перевірка середовища 2026-11-04

| Інструмент | Побачений стан |
|---|---|
| Git | 2.51.0.windows.2 |
| .NET SDK | Спочатку 9.0.306; пізніше власник надав список із 9.0.306 і 10.0.403 та `dotnet --version` = 10.0.403 |
| Node.js | v24.21.0 |
| npm | 11.19.0 через `npm.cmd` |
| Docker CLI | 29.2.1 |
| Docker Compose CLI | v5.1.0 |
| VS Code | Executable знайдено; extensions/workloads не перевірені |
| GitHub CLI | Не знайдено; він необов’язковий |

Docker version commands повернули warning про відмову доступу до user config у середовищі помічника. Це **не доводить**, що Docker Desktop зламаний. Engine/daemon readiness, WSL2, доступ до socket і запуск container не перевірялися. Docker credentials/config не читалися.

## Найближчий крок власника

Cancellation user-verified: власник перервав Runner після двох recovery 502 probes, отримав «Запуск скасовано», Cleanup succeeded і exit 130. Наступний quote повернув 200. Другий echo показав 0, бо попередній echo завершився успішно, не через зміну коду Runner. Cleanup path при Ctrl+C підтверджений для цього запуску; exact early-restoration time не виміряно. Наступне — docs commit і завершення failure-observation-spike через PR/merge власником, потім structured experiment observations/report. Timeout/cleanup-failure/crash cases й повний E03 з OTel/native ownership лишаються pending.

Full-cycle Runner user-verified: власник надав повний output baseline 3×200 → activation → stub 500 → DemoApi 502 → recovery probes 502, потім 200 → Cleanup succeeded → Experiment passed, exit 0. Один позитивний запуск доведено; cancellation/failure cleanup, recovery timeout і missing-service cases ще не перевірені. Poll interval 1s не дає точного recovery latency; дані status/time-to-headers поки лише в console, structured report відсутній. Наступне — commit Runner/docs, потім перевірка cancellation cleanup і збереження observations. Це tiny local HTTP spike, не завершений E03/Agent/OTel.

Runner baseline: власник надав output трьох HTTP 200 (42.8/1.3/0.6 ms до headers), exit 0. Наступна інструкція — повний tiny runner baseline → activation → stub 500 → DemoApi 502 → polling recovery → finally reset із незалежним 5s token. Fault intent відмічається перед POST, cleanup failure дає окремий nonzero outcome. Stub має спільний global fault state: лише один локальний експеримент одночасно, без session ownership; це не production/Agent guarantee. Код та full-cycle run ще pending.

Наступна навчальна ітерація Runner: власнику надано створення console project spikes/Seism.Experiment.Spike (net10.0) і baseline-only код: 3 послідовні GET quote, elapsed time до headers, expected status 200, finite timeout/cancellation/nonzero failure exit. Новий project/його запуск ще pending. Активація fault, recovery loop, cleanup та report додаються після перевірки baseline; цей крок не є завершеним автоматичним experiment runner.

Останній результат: власник надав повний curl output керованого HTTP 500 TTL scenario: activation=200 із durationSeconds=15, stub price=500, DemoApi quote=502; пізніший quote=200 до explicit reset, reset=200. Отже manual bounded fault/recovery підтверджено для цього запуску. Exact recovery latency не виміряна (лише пізніший successful probe); early reset during active fault окремо не перевірений. Наступне — commit stub/docs, далі repeatable runner із phase/status/duration observations. Це ще не OTel, architecture graph чи повний Agent.

Recovery підтверджено: власник повідомив quote=200 після restart stub без restart DemoApi; live curl помічника також отримав 200 і price=100/currency=UAH. Manual outage cycle завершено. Наступна інструкція: у stub додати POST /faults/http-500 з fixed TTL 15s та POST /faults/reset; expiry через monotonic Stopwatch timestamp/Interlocked. Stub health лишається liveness. Це local synthetic HTTP fault, не Agent/proxy або fault довільного зовнішнього API. Новий код і перевірки ще pending, application files змінює власник.

Спостереження першої відмови: після stop stub власник отримав DemoApi /health=200, /api/quote=504 із timeout title. Прямий curl помічника до 5111 не встановив з'єднання, повернув curl error 7 приблизно через 2.035s. Це узгоджується з тим, що HttpClient timeout=2s спрацював раніше завершення connect error. Початкове очікування лише 502 було занадто вузьким: для manual outage допустимі 502 або 504 залежно від першої помилки. Код не змінюємо; наступне — restart stub і перевірка quote=200. Recovery ще pending.

Оновлення DemoApi: власник створив другий web target із HttpClient до stub. Власник і помічник перевірили live loopback:5112 /health → 200 healthy, /api/quote → 200 price=100/currency=UAH. Наступне — commit DemoApi/docs, потім ручний stop/restart тільки stub і перевірка quote 502 → 200 при збереженому health DemoApi. Failure/recovery ще pending. Це уточнення замінює нижче попередній статус «DemoApi ще не створений».

Актуальний стан 2026-11-05: manifest-analysis merged у main (d438f7a), поточна гілка failure-observation-spike. Власник створив Seism.DependencyStub net10.0 за [коротким планом](../planning/failure-observation-spike.md), committed у d87172a; tracking origin підтверджено. Live HTTP checks помічника підтвердили /health → 200 з {status: healthy}, /api/price → 200 з {price: 100, currency: UAH} на loopback:5111. Наступна інструкція — створити Seism.DemoApi на loopback:5112, GET /api/quote → named HttpClient → stub /api/price, timeout 2s, cancellation, 502/504 mapping. DemoApi ще не створений/не перевірений; faults/telemetry ще не реалізовані. Пункти нижче зберігають історію попереднього етапу.

1. Власник зробив commit і merge PR #1; screenshot показав merge у main. Локально поточна гілка `manifest-analysis`, робоче дерево чисте до цієї правки docs. Після інструкції sync/branch/test власник повідомив, що все добре; detailed test output не надано.
2. Власник надав output test-first перевірки PackageJsonAnalyzer: total 6, succeeded 5, failed 1; Express test падав з NotImplementedException. Потім реалізував FileStream/JsonDocument.ParseAsync з CancellationToken і пошук express у dependencies; поточні файли прочитано. Після інструкції green run власник відповів «готово», detailed output не надано. Integration у scanner відсутня.
3. Analyzer повертає назви знайдених технологій; scanner надалі додаватиме relative EvidencePath. Package declaration — hint, не runtime proof. Початковий scope — dependencies; devDependencies розглянути окремо.
4. Reparse-point behavior і CLI invalid flags/exit codes ще окремі pending checks. Поточний spike не є architecture graph або resilience testing engine.
5. Negative cases (без Express / лише devDependencies), pre-canceled token і valid JSON понад 1 MiB додані власником. Помічник перевірив red run: 9 passed, 1 failed (size limit). Після bounded async reader до 1 MiB + 1 byte власник коротко підтвердив успіх; detailed green output не надано. 1 MiB — політика spike, не npm restriction.
6. Власник підтвердив expected red run для invalid shape, потім отримав validation implementation і commit instructions. Локальний log показує e5bd205 (`feat: add bounded async package.json analyzer`), робоче дерево чисте до цієї правки docs. Detailed green test output не надано.
7. Власник реалізував ScanAsync enrichment поверх filename-only Scan та CLI await/catch JsonException. Помічник перевірив suite: усі 15 tests passed. Integration committed у 8be72a1. Потім перевірено CLI на work/express-demo: human і JSON дають дві знахідки Express/ecosystem із backend/package.json, exit 0. Некоректний work/invalid-manifest-demo дає JSON error із шляхом, без success JSON; LASTEXITCODE явно перевірений як 3. Некоректний JSON поки fail-fast, не silent partial success. Наступне — docs commit, PR/merge manifest-analysis власником; ці Git actions ще не виконані помічником. Після гілки перейти до E03 feasibility spike замість розширення framework catalog.

## Відкриті питання

- Ліцензія майбутнього коду; repository URL уже відомий.
- Кафедральні вимоги, фактичний дедлайн, доступні години на тиждень.
- Остаточний primary IDE (наявний VS Code підходить; Visual Studio/Rider не є обов’язковими).
- Supervisor і PID/process-tree ownership для native Windows Agent; перевірити spike до claims про recovery.
- Остаточний набір додаткових Roslyn/K8s/network/Kafka можливостей — тільки після стабільного ядра й оцінки часу.

## Як продовжити

Використати handoff.md. Першим повідомленням нового помічника має бути короткий factual стан і допомога з наступним малим кроком; не повторне проєктування всього продукту.
