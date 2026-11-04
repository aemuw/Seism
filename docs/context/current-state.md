# Поточний стан

Оновлено: 2026-11-04. Оновлювати наприкінці змістовного робочого етапу.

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
- Program.cs підтримує `<path> [--json]`: System.Text.Json, camelCase/indented array, human output окремо, errors у stderr. Реалізацію прочитано; власник коротко підтвердив попередні normal/JSON/empty перевірки без окремого transcript. JSON change поки uncommitted; зовнішній parser/exit-code checks ще не виконані.
- Власник окремо попросив враховувати async/await у подальшій розробці; правило appropriate async I/O/CancellationToken додано в AGENTS.md і collaboration. Filename-only scanner поки використовує synchronous enumeration API.

## Ще не зроблено

- Є початковий root-only discovery spike; recursive scan/framework/package parsing та інші ecosystem rules runtime-перевірками ще не підтверджені. Основний solution, React app, migrations і CI workflow відсутні.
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

1. Зберегти pure JSON fixture scan у ignored `work/discovery-result.json` через shell redirect і no-build mode; зовнішнім Node JSON.parse перевірити array та length 3. Це наступна навчальна перевірка, ще не виконана помічником/не підтверджена власником.
2. Зафіксувати JSON change з docs комітом; PR/merge наразі не робити.
3. Далі bounded traversal із exclusions/cancellation у потрібному обсязі й читання supported manifests. Для file content читання використовувати appropriate async API; enumeration не робити fake async.
4. Missing/invalid flags/exit codes ще потребують явних перевірок; native/fault execution поки не починаємо. Manifest hint не дорівнює runtime dependency.

## Відкриті питання

- Ліцензія майбутнього коду; repository URL уже відомий.
- Кафедральні вимоги, фактичний дедлайн, доступні години на тиждень.
- Остаточний primary IDE (наявний VS Code підходить; Visual Studio/Rider не є обов’язковими).
- Supervisor і PID/process-tree ownership для native Windows Agent; перевірити spike до claims про recovery.
- Остаточний набір додаткових Roslyn/K8s/network/Kafka можливостей — тільки після стабільного ядра й оцінки часу.

## Як продовжити

Використати handoff.md. Першим повідомленням нового помічника має бути короткий factual стан і допомога з наступним малим кроком; не повторне проєктування всього продукту.
