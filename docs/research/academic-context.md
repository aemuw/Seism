# Диплом, предмети й оцінювання

Оновлено: 2026-11-04. Методичок кафедри, затвердженого deadline і rubric комісії ще немає. Нижче — робочі формулювання й оцінки, не офіційне затвердження.

## Тема

**«Метод і програмна платформа архітектурно-орієнтованого тестування відмовостійкості гетерогенних програмних систем на основі графа залежностей та телеметрії»**.

Прикладне формулювання: **«Розроблення програмної платформи аналізу архітектури та контрольованого тестування відмовостійкості гетерогенних програмних систем»**.

«Метод» у темі виправданий, якщо робота описує і оцінює власну процедуру evidence fusion/recommendation/impact comparison. Сам інтеграційний UI ще не доводить наукову новизну. Остаточне формулювання погодити з керівником за методичками.

## Короткий опис для керівника

Seism — платформа на C#/.NET для аналізу архітектури та контрольованого тестування відмовостійкості гетерогенних програмних систем. Вона поєднує конфігурацію розгортання/запуску й OpenTelemetry в єдиний граф ресурсів та залежностей із зазначенням походження інформації. За графом, технологіями та критичними бізнес-процесами рекомендує експерименти, виконує обмежені в часі ін’єкції, перевіряє гіпотези й відновлення, зіставляє прогнозований вплив зі спостереженою деградацією. Плануються Docker Compose та мінімальний managed local process profiles; Docker не обов’язковий для тестованого проєкту. Експериментальна частина оцінює discovery quality, impact analysis, execution/cleanup timings і overhead на відтворюваних прикладах різними мовами.

## Внесок, який можна захищати

1. Типізована unified model з logical/deployment separation та provenance.
2. Пояснюване поєднання конфігураційних/runtime evidence із unknown/conflicting states.
3. Capability/technology/flow-aware rule recommendations.
4. Predicted vs observed impact comparison, де uncertainty і evidence tiers явні.
5. Reproducible empirical evaluation та fragile/resilient controls.

Аналоги вже мають discovery, scenarios/probes, reports і AI. Не заявляти «перші у світі polyglot/architecture-aware». Систематичний literature review ще попереду; product documentation review не доводить академічної унікальності.

## Зв’язок із предметами

Назви взято з видимого screenshot у розмові; частина обрізана. Не розшифровувати невідомі скорочення без навчального плану.

| Предмет | Застосування |
|---|---|
| Основи програмування | Parsers, algorithms, collections, async operations |
| ООП | Resource model, interfaces, composition, adapter responsibility |
| Основи програмної інженерії | Requirements, architecture, tests, versioning, docs, tradeoffs |
| Бази даних | PostgreSQL schema, relations, transactions, indexes, snapshots/history |
| Internet-програмування | HTTP API, web UI, authentication, realtime і agent communication |
| Дискретна математика | Directed graphs, reachability, SCC, dependencies |
| Теорія ймовірностей | Repeats, random faults, sampling, uncertainty/CI; heuristic score не probability |
| Комп’ютерна графіка | Topology visualization/layout/interaction; готова бібліотека обмежує власний graphics contribution |
| Архітектура ПК | Processes, memory, CPU і execution resources; допоміжно, не ISA design |
| Організація комп’ютерних… | Якщо це networks: TCP/DNS/latency/packet loss; повна назва не підтверджена |
| ІЗВП / Інструментальні засоби… | Імовірний зв’язок із UI/tooling; розшифрування не підтверджено |
| Розробка мобільних… | Базовий продукт не потребує mobile client |
| Пакети прикладних програм | Допоміжне опрацювання результатів/матеріалів |
| Охорона праці / безпека життєдіяльності | Організаційні/методичні розділи, не chaos engine |

Не додавати зайву mobile/graphics функцію тільки для формального охоплення всіх предметів.

## Оцінка концепції в обговоренні

Помічник оцінив концепцію **84/100**: practical problem 18/20, technical depth 19/20, interdisciplinarity 14/15, empirical part 12/15, differentiation 10/15, feasibility 11/15. Це суб’єктивна rubric-based оцінка задуму, не реальний бал комісії, benchmark чи ймовірність комерційного успіху.

Сильні сторони: нетривіальна модель/алгоритми, distributed behavior, privileged execution/recovery, measurable experiments, яскрава demo «дефект → виправлення target → повторний тест». Слабкі: scope creep, складна identity/telemetry, недоведена новизна, overlap конкурентів, integration-only ризик.

Оцінка стане переконливою лише за working prototype і власних результатів. Стартапова гіпотеза перевіряється інтерв’ю/пілотами: time-to-first-experiment, повторне використання, конкретні знайдені дефекти, adoption/cost. Оцінка диплома цього не замінює.

## Експериментальний мінімум

Ground truth до tuning; topology без БД, API+DB/cache, polyglot async; fragile/resilient і conditional dependency; precision/recall detection/discovery; prediction та impact detector окремо; unknown coverage; action/cleanup latency; crash recovery; telemetry/proxy overhead ablation. Повний метод/targets у technical-design §33. Thresholds — planned acceptance criteria, не отримані результати.

Дані, джерела, command/environment і limitations збирати під час розробки. На завершенні адаптувати текст до методичок, не вигадувати заднім числом успішні експерименти.
