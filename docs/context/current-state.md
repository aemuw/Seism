# Поточний стан

Оновлено: 2026-11-04. Оновлювати наприкінці змістовного робочого етапу.

## Реально зроблено

- У новій робочій папці створено Seism і документацію для перенесення контексту.
- Повний попередній дизайн перенесено з ChaosLab-technical-design-uk, назву змінено на Seism, пізніші уточнення додано.
- Поруч створено `Дипломна документація/` та `Методичні матеріали/` з описами призначення.
- Є контекст, decision log, roadmap/backlog, setup, GitHub guide, collaboration/maintenance, sources і academic notes.

## Ще не зроблено

- Немає application code, .NET solution, React app, package manifests, migrations чи CI workflow.
- Не виконано discovery/fault/telemetry spikes. Жодна product capability не позначена verified.
- Git не ініціалізовано. Немає commits, remote URL чи створеного цим помічником GitHub repository; нічого не push-илося.
- Не встановлено .NET 10 чи інші залежності в межах цієї роботи.
- Методичок і затверджених кафедрою критеріїв у workspace поки немає; academic requirements не підтверджені.

## Перевірка документації під час перенесення

- У Seism: 19 Markdown-файлів і 2 repository hygiene files; окремо 2 README в сусідніх папках.
- Перевірено 38 локальних Markdown links: missing targets не знайдено.
- У technical-design збережено 36 numbered sections; code fences парні, replacement-character encoding errors не знайдено.
- Незалежний read-only review контексту/рішень/native profile/setup workflow не виявив матеріальних суперечностей; після цього додатково узгоджено Compose-first фрази в повному дизайні.
- `.git` відсутній у Seism і батьківській робочій папці. Software build/tests не запускалися, бо product code ще немає.

## Перевірка середовища 2026-11-04

| Інструмент | Побачений стан |
|---|---|
| Git | 2.51.0.windows.2 |
| .NET SDK | Тільки 9.0.306 у результаті `dotnet --list-sdks`; .NET 10 відсутній у цьому переліку |
| Node.js | v24.21.0 |
| npm | 11.19.0 через `npm.cmd` |
| Docker CLI | 29.2.1 |
| Docker Compose CLI | v5.1.0 |
| VS Code | Executable знайдено; extensions/workloads не перевірені |
| GitHub CLI | Не знайдено; він необов’язковий |

Docker version commands повернули warning про відмову доступу до user config у середовищі помічника. Це **не доводить**, що Docker Desktop зламаний. Engine/daemon readiness, WSL2, доступ до socket і запуск container не перевірялися. Docker credentials/config не читалися.

## Найближчий крок власника

1. Прочитати setup-windows.md і встановити .NET 10 SDK, якщо його ще немає після цього snapshot.
2. Створити порожній GitHub repo `Seism` (рекомендовано private на час розробки) і взяти HTTPS URL.
3. За github-workflow.md ініціалізувати **наявну** папку Seism, зробити перший commit документації, додати remote і push. Не clone поверх непорожньої Seism.
4. Після GitHub/setup разом підготувати мінімальний spike і пояснити кожен крок. Не починати автоматично великий solution.

## Відкриті питання

- GitHub username/repository URL і ліцензія майбутнього коду.
- Кафедральні вимоги, фактичний дедлайн, доступні години на тиждень.
- Остаточний primary IDE (наявний VS Code підходить; Visual Studio/Rider не є обов’язковими).
- Supervisor і PID/process-tree ownership для native Windows Agent; перевірити spike до claims про recovery.
- Остаточний набір додаткових Roslyn/K8s/network/Kafka можливостей — тільки після стабільного ядра й оцінки часу.

## Як продовжити

Використати handoff.md. Першим повідомленням нового помічника має бути короткий factual стан і допомога з наступним малим кроком; не повторне проєктування всього продукту.
