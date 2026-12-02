# Поточний стан

Оновлено: 2026-12-02. Оновлювати наприкінці змістовного робочого етапу. Історія окремих кроків — у [CHANGELOG](../CHANGELOG.md), а не тут.

## Git

- Репозиторій: https://github.com/aemuw/Seism (доступний для читання станом на 2026-12-02).
- `main` = `origin/main`, коміт `cffb808` (злитий PR #3 `failure-observation-spike`). Робоче дерево чисте.
- Злито PR: #1 `first-discovery-spike`, #2 `manifest-analysis`, #3 `failure-observation-spike`.
- Середовище власника: Windows, Git 2.51, .NET SDK 10.0.403 (user-reported), Node 24, Docker CLI 29 (daemon не перевірявся).

## Що реально є в коді

| Частина | Що вміє | Як підтверджено |
|---|---|---|
| `spikes/Seism.Discovery.Spike` | Рекурсивний обхід папки (ліміти глибини/елементів, виключення `.git`, `bin`, `obj`, `node_modules` тощо, symlink пропускаються), знаходить `.csproj`, `package.json`, Python/JVM manifests; читає `package.json` і знаходить `express`; вивід текстом або `--json`; помилка в некоректному manifest дає exit 3 | 15 xUnit-тестів (власник підтвердив успіх; помічник на 2026-11-05 бачив 15 passed); CLI перевірено вручну |
| `tests/Seism.Discovery.Spike.Tests` | Тести scanner і `PackageJsonAnalyzer` | Див. вище |
| `spikes/Seism.DependencyStub` | HTTP-сервіс на `127.0.0.1:5111`: `/health`, `/api/price`, `POST /faults/http-500` (15 с), `POST /faults/reset` | Live curl власника і помічника |
| `spikes/Seism.DemoApi` | HTTP-сервіс на `127.0.0.1:5112`: `/health`, `/api/quote` через `HttpClient` до стаба; timeout 2 с; 502/504 | Live curl; manual outage 504, відновлення 200 |
| `spikes/Seism.Experiment.Spike` | Runner: 3 baseline-запити → активація відмови → перевірка → очікування відновлення (до 25 с) → cleanup у `finally`; exit 0/1/2/3/130 | Output власника: повний цикл passed, Ctrl+C → cleanup → 130 |

## Чого ще немає

- Основного solution (`src/`), API, PostgreSQL, Agent, SQLite journal.
- OpenTelemetry, workload, structured report, граф, recommendations, UI, CI.
- Управління native-процесом (ownership, supervisor), ін'єкції через проксі.
- Тестів для Runner, DemoApi, DependencyStub.
- Окремих перевірок: crash під час відмови, збій cleanup, recovery timeout, відсутній сервіс, числові exit codes CLI.

## Що доведено, а що ні

- Доведено: у дуже малому локальному HTTP-прикладі можна запустити контрольовану відмову, спостерігати вплив на залежний сервіс, дочекатися відновлення і гарантовано викликати reset навіть при Ctrl+C.
- Не доведено: ін'єкція ззовні (через проксі), telemetry identity, native-процес без Docker, crash-safe cleanup. Саме вони — головні технічні ризики E03. Стаб сам імітує відмову, тому це репетиція Runner, а не доказ керування чужим сервісом.

## Відомі недоліки коду спайків

- У `DiscoveryScanner` жорстко виключена папка `work`; це локальне налаштування, яке не має потрапити в ядро.
- Перевищення глибини обходу кидає виняток, а не додає попередження в результат.
- Спільний глобальний стан відмови в стабі: лише один експеримент одночасно, без власника сесії.
- Порти в Runner/DemoApi захардкоджені; один вимір затримки на фазу; recovery визначається опитуванням раз на секунду.

Спайки — одноразові. До ядра переносимо перевірений підхід, а не код сліпо (roadmap §5, п. 10).

## Відкриті питання

- **Дедлайн і години на тиждень** — невідомі; від них залежить, скільки розширень лишиться в плані.
- Кафедральні вимоги/методички — відсутні.
- Ліцензія майбутнього коду.
- Supervisor і ownership для native Windows Agent — потрібен spike (D025).
- Набір розширень (Roslyn/K8s/Kafka/AI) — лише після стабільного ядра.

## Режим роботи (з 2026-12-02)

Див. D029 і [collaboration](../development/collaboration.md). Коротко: власник сам вносить код, помічник дає файли повністю й пояснює; у чаті помічник не має доступу до git власника, тому docs-зміни передаються готовими файлами.

## Наступний малий крок

Рекомендовано (D030, статус recommended): завершити ризикову частину E03 — спочатку Slice B (Agent-прототип, який запускає і зупиняє власний native-процес з перевіркою ідентичності), потім Slice A (відмова через проксі + мінімальний OTel). Тільки після цього — solution `src/`.
