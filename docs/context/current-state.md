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
- Власник створив console project `spikes/Seism.Discovery.Spike` на net10.0 і замінив template на root-only manifest scanner. Read-only перевірка Program.cs підтвердила args/path checks, filename rules, evidence output та IOException/UnauthorizedAccessException handling. Поточна гілка — `first-discovery-spike`, spikes поки untracked.
- Власник надав фактичний output трьох перевірок: `.csproj` у valid project folder знайдено; missing argument показує usage; nonexistent folder дає зрозумілу помилку. Це manual user-reported verification, не automated test suite. Exit codes і no-manifest case ще не підтверджені запуском.
- Є `docs/planning/development-roadmap.md`: повна карта E00–E18 з milestones, навчальними темами й gates. Поточний етап E01: scanner реалізовано, до закриття лишився no-manifest check і meaningful commit.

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

1. Запустити root-only scanner на корені Seism (`-- .`): там немає supported root manifests, `.csproj` знаходиться глибше. Очікується no-manifest message без recursion.
2. Переглянути й commit pending roadmap/docs окремо від scanner code; перевірити, що bin/obj ігноруються. Commit/push виконує власник.
3. Після фіксації E01 перейти до E02: structured TechnologyFinding і відділення scan від Console output. Manifest hint не дорівнює runtime dependency.

## Відкриті питання

- Ліцензія майбутнього коду; repository URL уже відомий.
- Кафедральні вимоги, фактичний дедлайн, доступні години на тиждень.
- Остаточний primary IDE (наявний VS Code підходить; Visual Studio/Rider не є обов’язковими).
- Supervisor і PID/process-tree ownership для native Windows Agent; перевірити spike до claims про recovery.
- Остаточний набір додаткових Roslyn/K8s/network/Kafka можливостей — тільки після стабільного ядра й оцінки часу.

## Як продовжити

Використати handoff.md. Першим повідомленням нового помічника має бути короткий factual стан і допомога з наступним малим кроком; не повторне проєктування всього продукту.
