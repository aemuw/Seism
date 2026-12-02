# Журнал рішень

Оновлено: 2026-12-02. User-confirmed вимога не означає implemented. Повна технічна аргументація — у design documents.

| ID | Рішення / напрям | Статус | Причина / межі |
|---|---|---|---|
| D001 | Назва Seism | user-confirmed | Обрана після shortlist; ChaosLab історична |
| D002 | Core переважно C#/.NET, targets polyglot | user-confirmed | Мова платформи не обмежує аналізовані системи |
| D003 | Docker може бути, але не обов’язковий для target | user-confirmed | Пряме останнє уточнення власника |
| D004 | Compose + managed LocalProcess profiles | recommended для виконання D003 | Мінімальний native scenario; не arbitrary process control |
| D005 | Docker-only MVP target scope | superseded by D003/D004 | Зберігаємо Compose profile, прибираємо обов’язковість Docker target |
| D006 | Modular monolith Control Plane + Agent | recommended | Мінімум розподіленої складності, isolation привілеїв |
| D007 | .NET 10 LTS / ASP.NET Core | recommended | Стабільний supported runtime; власник надав вивід про SDK 10.0.403 |
| D008 | React/TypeScript/React Flow | recommended | Interactive graph і web/remote accessibility; Blazor розглядався |
| D009 | PostgreSQL graph tables + in-memory algorithms | recommended | Не додавати graph DB без потреби |
| D010 | SQLite persistent Agent journal | recommended | Незалежне від Control Plane відновлення |
| D011 | Без Redis/RabbitMQ у backend Seism | recommended | Durable jobs у PostgreSQL достатні; demo — інше |
| D012 | OTel Collector + Prometheus + Jaeger | recommended | Готові transport/storage/query tools, не писати свій observability stack |
| D013 | Evidence provenance і configured/observed/unknown | design invariant | Discovery incomplete; score — heuristic, не probability |
| D014 | Rule recommendations і deterministic verdict | design invariant | AI не source of truth, software працює без LLM |
| D015 | AI report explanation optional | recommended | Після стабільного ядра; один provider, bounded redacted context |
| D016 | Production/Unknown execution locked | MVP design boundary | Explicit allowlist, cleanup і credible safety спочатку |
| D017 | Roslyn optional, бажане перше розширення | recommended | Вузькі syntax rules після ядра; не всі мовні semantic analyzers |
| D018 | K8s/Kafka/DNS/loss/multi-fault не всі mandatory | open extension choices | Власник питав про можливість, повний перелік не затверджував |
| D019 | .NET Aspire optional | recommended | Не requirement до target і не блокер першого spike |
| D020 | GitHub workflow | user-confirmed | Репозиторій https://github.com/aemuw/Seism; origin налаштовано |
| D021 | Навчальна покрокова співпраця | user-confirmed | Готовий код із поясненнями, власник залучений у процес |
| D022 | Portable docs/AGENTS/context handoff | user-confirmed | Різні чати, моделі й акаунти; files — спільна пам’ять |
| D023 | Seism repo окремо від записки/методичок | user-confirmed layout, folder names recommended | Не публікувати всю папку диплома випадково |
| D024 | Empty GitHub remote + init existing folder | recommended | Seism уже містить docs, clone поверх неї не потрібен |
| D025 | Native Agent supervisor/ownership implementation | open, spike required | Docker restart guarantee не переноситься на Windows process |
| D026 | Жодної вигаданої implementation/benchmark claim | working rule | Verified status тільки за фактичних перевірок |
| D027 | Назви гілок без префікса інструмента/помічника | user-confirmed, 2026-11-04 | Наприклад `first-discovery-spike` |
| D028 | Короткий головний README: назва й задум продукту | user-confirmed, 2026-11-04 | Без робочих інструкцій і згадок про співпрацю з помічниками; контекст лишається в docs |
| D029 | Режим роботи без доступу помічника до файлів власника: власник вносить код сам, помічник дає файли повністю й пояснює; docs-зміни передаються готовими файлами | user-confirmed, 2026-12-02 | Чат не має доступу до локального git; Cowork/Code-режим недоступний за поточним тарифом |
| D030 | Порядок після spike: спочатку ризикова частина E03 (native-процес, відмова через проксі, мінімальний OTel), потім тонкий наскрізний зріз CLI → Core → Agent → відмова → JSON-звіт, і лише потім PostgreSQL/UI | recommended, 2026-12-02 | Найризиковіші припущення мають бути доведені до масштабної розробки; не оголошено рішенням власника |

## Як додавати запис

Наступний ID, дата, проблема, рішення/статус, причина, наслідки, які docs/code змінилися. Для істотного tradeoff додати ADR і link; не створювати бюрократію для кожного перейменування local variable.
