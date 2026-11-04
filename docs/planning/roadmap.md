# Roadmap: реалістичний дипломний прототип

Це короткий календарний огляд. **Повна карта E00–E18 із задачами, навчальними темами, milestones і gates — [development-roadmap.md](development-roadmap.md)**. Для вибору наступної роботи читати її та актуальний current-state; цей файл не є твердженням, що підготовку ще не почато.

Оновлено: 2026-11-04. Це estimate, не календарний дедлайн кафедри. Початкове припущення — 24 тижні по 20–25 зосереджених годин; реальний час власника ще невідомий. Native target profile додає scope; компенсуємо шириною функцій, а не мовчазним перевантаженням.

## Порядок до програмування

1. Portable docs і структура — створено.
2. .NET 10 SDK, Git/IDE, GitHub repository — підготовлено; console template у гілці first-discovery-spike запускається за підтвердженням власника.
3. Поточне: перший read-only scanner, потім мінімальні runtime viability spikes. Створювати тільки потрібні projects/demo.
4. Не scaffold весь enterprise solution до розуміння vertical slice.

## Шість місяців, рекомендований розподіл

| Тижні | Результат / gate |
|---|---|
| 1–2 | Setup + мінімальні Compose/OTel/route і managed-process spikes; факти про identity/cleanup/OS |
| 3–4 | Unified model, manual manifest, identity, read-only discovery; clarified native supervisor |
| 5–8 | Agent journal/leases, safe Docker+managed-process actions; restart/disconnect tests |
| 9–12 | Telemetry binding/query adapters, workload/assertions, simple graph UI; fragile/resilient differentiation |
| 13–16 | Recommendations, impact/drift comparison, report, small polyglot demo; ground truth |
| 17–20 | CLI/CI, labelled evaluation/ablation, supported matrix, hardening; optional Roslyn тільки за резерву |
| 21–24 | Feature freeze, bug fixes, дипломний текст, аналіз реальних результатів, rehearsal |

Якщо spikes займають більше, скоротити UI polish, parser rules, demo business logic або optional faults. Не скорочувати safety/measurement evidence і не називати необроблені failure cases «успішними».

## Мінімум на захист

- Docker/Compose scenario і один target без Docker, запущений як managed process; readiness обох доведена запуском.
- Logical/deployment graph + evidence/unknowns, manifests/config і runtime observations.
- Relevant rule suggestions; single fault, hypothesis, bounded duration, abort, owned cleanup.
- Baseline/fault/recovery, report із predicted/observed impact і limitations.
- Fragile/resilient variants, без-БД приклад, polyglot fixtures/demo; обсяг чотирьох runtime languages залежить від часу.
- Reproducible evaluation і один CI path; no-AI працездатність.

Детальні acceptance targets — technical-design §33/36 і backlog. Чотиримісячний варіант потребує додаткового скорочення; не гарантувати всі profiles+мови+rich UI за 8–10 годин на тиждень.

## Після диплома

| Етап | Scope |
|---|---|
| v1 | Real pilot repos, UX/setup simplification, remote Linux agents/team auth, Aspire import, sequential scenarios, optional AI reports |
| v2 | K8s execution, broader language adapters, gRPC faults, scoped DNS/network, deeper async analysis за попитом |
| v3 | Managed collaboration/governance, larger-scale telemetry, advanced concurrent scenarios; production readiness як окрема велика програма перевірок |

Можливість перетворення на стартап не є вимогою одразу будувати SaaS. Потребу перевіряти інтерв’ю/пілотами й повторним використанням, а не оцінкою «ідея подобається».
