# Передача контексту іншому помічнику

Цей файл можна передати в новий чат або відкрити разом із repository. Він не прив’язаний до акаунта, provider чи конкретного інструмента.

## Готове вступне повідомлення

> Ми розробляємо Seism — architecture-aware polyglot resilience testing platform для диплома/курсача, переважно на C#/.NET. Прочитай AGENTS.md, README.md, docs/context/current-state.md, docs/context/project-context.md і docs/decisions/decision-log.md. Перед технічною роботою прочитай відповідні розділи docs/design/technical-design-uk.md та docs/design/non-docker-support.md. Перевір реальні файли й Git state. Docker може бути, але не є обов’язковим для тестованого проєкту; DockerAdapter і managed LocalProcessAdapter — різні execution profiles. Не плутай Docker для інфраструктури Seism із вимогою containerize target. Працюємо українською, поступово, з моєю активною участю: пояснюй призначення кожного кроку, давай готовий код невеликими порціями, допомагай запускати й розбирати результати. Не реалізовуй мовчки весь диплом і не розширюй scope без потреби. Оновлюй потрібні документи разом зі змінами. Скажи, що реально готово й який найближчий малий крок згідно current-state. Моє поточне завдання: [дописати конкретну задачу].

## Що перечитати за типом задачі

| Задача | Документи |
|---|---|
| Setup/GitHub | development/setup-windows.md, github-workflow.md |
| Architecture/scope | context/project-context.md, decisions/decision-log.md, planning/development-roadmap.md (детально), planning/roadmap.md (календар) |
| Agent/faults | design/technical-design-uk.md §§11–15, 23, 26; non-docker-support.md |
| Graph/discovery | technical-design-uk.md §§5–10, 16–20 |
| UI/DB | technical-design-uk.md §§21–25, 34 |
| Academic text/evaluation | research/academic-context.md, sources.md; technical-design §§29–36 |
| Завершення етапу | development/documentation-maintenance.md, current-state.md, CHANGELOG.md |

## Правила передачі

- Не покладатися лише на це вступне повідомлення: current-state змінюється з розвитком.
- Не копіювати secrets, tokens, private account details, DB connection passwords чи сирі production logs.
- Позначати last verified date і commands/results для environment, tests, benchmarks.
- Якщо інструмент не має filesystem access, передати вміст entry documents текстом; повний дизайн — за потреби.
- Якщо контекст різниться з кодом — дослідити й оновити docs. Не вигадувати минулий progress.

Це структурований зміст доступної розмови, а не дослівна стенограма всіх можливих повідомлень попередніх зовнішніх чатів.
