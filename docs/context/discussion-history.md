# Зміст обговорень і важливі уточнення

Зібрано 2026-11-04 із доступного контексту поточного чату й наданого bounded preview попередньої ChatGPT-розмови. Це змістовна історія, не дослівний transcript і не твердження, що прочитано всі старі зовнішні turns.

## 1. Початкова ідея

Попередній чат мав назву «Аналіз автономного месенджера», але обраний напрям — universal polyglot chaos/resilience platform. Власник наголосив: різні мови й stack, з БД/без БД; .NET — мова самої платформи, не обмеження targets. Побічну ідею аналізу POST/GET для phishing detection власник просив не включати в основний напрям; її не переносимо в backlog.

## 2. Повне проєктування

Власник замовив критичний розбір, конкурентів, unified model, discovery, confidence, technology detection, adapters, faults, safety, experiments/scenarios, risk/recommendations, AI, telemetry, blast radius/drift, UI, backend/agents, schema, realtime, security/deploy/CI, MVP/demo/evaluation/roadmap/stack/spike і формальну тему. Результат — 36-розділовий technical-design, спочатку ChaosLab-technical-design-uk.md.

Принцип: одному студенту потрібен working prototype за 4–6 місяців, не enterprise platform заради складності. Початково рекомендовано Compose-only runtime MVP, modular monolith + privileged agent, OTel, graph у PostgreSQL, готові proxies, deterministic results. Compose-only обмеження згодом superseded.

## 3. Що виправлено після незалежного design review

До першого handoff перевірка виявила/уточнила:

- «Незалежний watchdog» означає незалежний від Control Plane, а не такий, що переживає власний process kill. Потрібен external supervisor і persistent journal; Docker/native guarantees різні.
- Потрібний explicit telemetry binding env/session/service/run, fresh abort observations і fail-closed lease renewal.
- Roslyn — optional після ядра, а не суперечливий mandatory analyzer в різних таблицях.
- Cleanup ownership вимагає exclusive operational control; невидимий намір Docker administrator неможливо надійно вгадати зі state.
- Proxy routes налаштовуються явно; scan не дає прозору ін’єкцію автоматично. PID/container identity, route bypass і connection pooling мають значення.

Це review документа, не verification software.

## 4. Питання про ширший scope, предмети й оцінку

Власник запитав, чи можна додати глибокий аналіз мов, K8s, Kafka, DNS/loss, multiple faults і production у курсач. Відповідь: частину — за результатами ядра; все в повноцінному вигляді не є реалістичним mandatory scope одного студента. Roslyn — найкращий перший кандидат; K8s спершу discovery, DNS/loss scoped Linux, Kafka спершу broker/lag, multiple faults спершу sequence. Production — окрема readiness/safety програма.

Обговорено, що generic infrastructure/protocol faults polyglot, але deep source semantics потребує language/framework adapters; pure static analysis не перевіряє реальну відмовостійкість. Monolith і без-БД systems не відкидаються. Кожна capability має prerequisites і unknown state.

Оцінка концепції для диплома — суб’єктивні 84/100 за rubric; startup potential не доведений. Вагу надають evidence fusion, graph reasoning, actual-vs-predicted comparison, safety/recovery і measured evaluation. Конкурентів не можна зводити до container killers. Повна rubric і предмети — academic-context.md.

## 5. Redis/RabbitMQ

Уточнено дві ролі: backend Seism не потребує цих компонентів; target demo може мати Redis як cache та RabbitMQ як asynchronous broker. PostgreSQL для storage самої Seism не означає обов’язкову БД у targets. RabbitMQ unavailable і consumer backlog потребують business/delivery assertions, не лише HTTP status.

## 6. Підтримка без Docker

Власник прямо запитав про target без Docker. Пояснено source/config/OTel/HTTP/TCP capabilities і необхідність LocalProcessAdapter для lifecycle. Рекомендовано спочатку керувати лише процесами, які Agent сам запускає, а не довільним host-wide attach.

Останнє пряме уточнення: **«докер може бути, але не обов'язковий для тестованого проєкту»**. Це user-confirmed requirement. Не перетлумачувати як «відмовляємося від Docker» чи «власна Seism infrastructure теж не може бути containerized». Native profile додано до дипломного плану; realization/supervisor не доведені.

## 7. Назва

Shortlist був Seism, Temper, Shear, Brink, Strain. Рекомендація Seism пояснювалася локальним поштовхом і поширенням впливу по системі. Власник обрав **Seism**. Domain/trademark/product conflicts не досліджувалися; назву не називати юридично вільною.

## 8. Робоча папка, GitHub і стиль співпраці

Власник під’єднав чат до `D:\college\по спеціальності\alma mater main` і попросив створити Seism поруч із папками власної дипломної документації та методичок. Перенести весь корисний доступний контекст, підтримувати docs до кінця розробки, робити їх придатними для різних моделей/чатів/акаунтів.

Власник хоче GitHub і реальний, але не надмірно бюрократичний workflow. Не хоче отримати непрозорий готовий диплом: помічник має пояснювати «як новачку», давати готовий код невеликими частинами, відповідати на питання, перевіряти результати й актуалізувати docs. Остаточна записка буде переформатована наприкінці відповідно до методичок. Нині не доручено видаляти робочі evidence/history або створювати весь код.

Деталі — collaboration.md, documentation-maintenance.md, AGENTS.md. Наступний крок — setup і first GitHub docs commit, а не мовчазний full implementation.
