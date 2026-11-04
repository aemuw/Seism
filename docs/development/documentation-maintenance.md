# Як підтримувати документацію

Документація — частина зміни, а не окреме завдання в кінці диплома. Немає прихованого сервісу, який сам її оновлюватиме: кожний розробник/помічник перевіряє ці правила у своєму робочому кроці.

## Що оновлювати

| Зміна | Файли |
|---|---|
| Завершено/почато етап, змінився blocker | context/current-state.md, planning/backlog.md |
| Погоджено новий scope/стек/поведінку | decisions/decision-log.md, context/project-context.md, відповідний design, roadmap |
| Додано API/schema/adapter/safety rule | design/technical-design-uk.md або окремий topical doc із link; acceptance tests |
| Змінилися installation/version requirements | development/setup-windows.md, compatibility notes після їх створення |
| Додано test/benchmark і реальні результати | evaluation document/artifacts із command, environment, date; current-state коротко |
| З’явилися кафедральні методички/дедлайн | research/academic-context.md, planning/roadmap.md; не копіювати чужі документи в code repo без потреби |
| Змінився workflow навчання | development/collaboration.md і AGENTS.md |
| Будь-яка суттєва зміна | docs/CHANGELOG.md одним коротким пунктом |

## Прості правила

1. Записувати дату й статус: proposed/recommended, user-confirmed, implemented, verified, superseded.
2. Рішення з причиною зберігати, відхилений варіант позначати superseded; не стирати контекст, потрібний для пояснення tradeoff.
3. Одна authoritative detail location; у summary docs — коротке правило й link. Якщо знайшли суперечність, виправити обидва місця в межах change.
4. «Перевірено» містить конкретний scope: OS, runtime, версії, команду/метод і результат. Date не є test evidence.
5. Не документувати вигадані deadlines, credentials, repo URLs, benchmarks або чужі рішення як user-confirmed.
6. Збереження контексту не вимагає сирої повної стенограми кожного чату. Зберігати вимоги, важливі уточнення, аргументи, невідоме та фактичний стан.
7. Не дублювати token/provider/account-specific конфігурацію у загальних docs.

## Мінімальний шаблон завершення етапу

```text
Дата:
Задача:
Що змінилося:
Що перевірено (команда/середовище/результат):
Що НЕ перевірено:
Рішення/відхилення від плану:
Оновлені документи:
Наступний малий крок:
```

На день створення документації software tests не запускалися, бо application code ще немає. Проводиться лише перевірка документації та read-only inventory середовища.
