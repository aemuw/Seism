# Історія змін

## 2026-12-02 — перенесення в новий чат, перепис current-state

- Новий помічник прочитав архів і git-історію (`main` = `origin/main`, `cffb808`), потім підтвердив, що GitHub-репозиторій читається і збігається з архівом.
- `current-state.md` переписано коротким актуальним станом; хронологічні нотатки лишаються в цьому changelog.
- Додано D029 (режим роботи без доступу до файлів власника) і D030 (рекомендований порядок: ризикова частина E03 → наскрізний зріз → ядро).
- Зафіксовано, що ключові ризики E03 (проксі-ін'єкція, OTel-ідентичність, native-процес, crash-safe cleanup) не доведені.
- Код не змінювався; тести помічник не запускав (немає .NET SDK у його середовищі).

## 2026-11-05 — Ctrl+C cleanup user-verified, підготовка PR

- User output: Ctrl+C під час recovery, canceled message, cleanup succeeded, exit 130; наступний quote=200.
- Повторний echo повернув 0 від попереднього echo, не від Runner. Exact early recovery timing не виміряно.
- Поточний tiny HTTP spike готовий до завершення окремої гілки; OTel, structured report і Agent/crash guarantees ще не реалізовані.

## 2026-11-05 — автоматичний fault/observe/recovery cycle user-verified

- User output: baseline 3×200, injected stub 500, downstream 502, recovery polling до 200, cleanup succeeded, experiment passed, exit 0.
- Один positive run підтверджено; cancellation/error cleanup і structured report залишаються pending. Recovery визначено polling, точний час не виміряно. Production або Agent guarantees не заявляються.

## 2026-11-05 — Runner baseline user-verified, інструкція full cycle

- Власник надав три baseline 200 та exit 0. Часи до headers не є загальним latency benchmark.
- Надано повний tiny runner із bounded recovery wait та independent cleanup token; full-cycle verification ще pending. Application files змінює власник.

## 2026-11-05 — Runner: інструкція baseline-only

- Надано власнику console scaffold і першу фазу Runner: три GET до DemoApi із status/time-to-headers, timeout і cancellation.
- Application files помічник не створював. Запуск baseline та automated fault/recovery ще pending.

## 2026-11-05 — HTTP 500 TTL: manual experiment підтверджено

- User curl output: activation=200 (15s), stub=500, DemoApi=502, пізніший quote=200 до explicit reset; reset endpoint=200.
- Відновлення після expiry спостережено; точний recovery timing не виміряно. Reset викликано вже після expiry, тому early-reset behavior ще не verified.
- Наступне — commit поточної поведінки, потім повторювані observations phase/status/duration; OTel і Agent ще відсутні.

## 2026-11-05 — manual recovery підтверджено, наступне HTTP 500 TTL

- Власник підтвердив recovery без restart DemoApi; live curl помічника отримав quote=200 з очікуваною ціною.
- Надано наступний код stub для bounded HTTP 500 на 15s і explicit reset. Monotonic deadline й atomic access; health лишається liveness. Новий fault код/запуск ще pending, не Agent capability.

## 2026-11-05 — outage: спостережено 504 замість очікуваного 502

- User output: health=200, quote=504 із timeout response під час stop stub.
- Direct curl до stub не встановив connection й завершився приблизно через 2.035s; timeout DemoApi=2s. Connect-failure timing узгоджується з observed timeout, але внутрішню socket cause HttpClient окремо не трасували.
- Уточнено manual-outage expectation: 502 або 504 залежно від timing, bounded failure при live API. Production code не змінювався, recovery ще pending.

## 2026-11-05 — Demo API baseline підтверджено

- Власник надав 200 output Demo API /health і /api/quote, quote містить price=100/currency=UAH. Помічник також перевірив обидва live endpoints: очікувані JSON bodies і 200.
- Наступне: commit DemoApi/docs власником, потім ручне зупинення тільки власного stub через Ctrl+C → quote 502 при live health 200 → restart stub → quote 200. Fault/recovery outcome ще не перевірений; це manual experiment, не Agent execution.

## 2026-11-05 — наступний крок: Demo API → Stub

- Stub commit d87172a і tracking origin підтверджено local Git state.
- Надано власнику DemoApi scaffold/code: named HttpClient, 2s timeout, request cancellation, 502/504 mapping. Це навчальний throwaway spike; product code помічник не створював, запуск і failure behavior ще pending.

## 2026-11-05 — DependencyStub baseline перевірено

- Власник створив minimal web project на net10.0 і надав HTTP output.
- Помічник перевірив live /health і /api/price на 127.0.0.1:5111: обидва 200, очікувані JSON bodies. Відсутнє health body у скопійованому output не відтворилося.
- Наступне — commit stub/docs, потім Demo API; faults, telemetry й automation ще не готові.

## 2026-11-05 — PR #2 merged, початок failure/observation spike

- Local main чиста, tracking origin/main; merge d438f7a підтверджено log.
- За погодженим tiny spike збережено короткий план двох local HTTP targets. Власнику надано перший крок створення DependencyStub; application code помічник не створював, запуск ще pending.

## 2026-11-05 — CLI перевірено, manifest-analysis готова до PR

- Local log: integration commit 8be72a1. Перевірено human і JSON CLI: Express/ecosystem з одним relative evidence, exit 0.
- Invalid manifest: зрозуміла JSON error зі шляхом, без success result; PowerShell LASTEXITCODE явно перевірений як 3.
- Власнику рекомендовано docs commit і PR/merge поточної гілки, потім E03 feasibility spike. Git actions помічником не виконувалися.

## 2026-11-05 — ScanAsync integration: 15 tests passed

- Власник замінив stub; помічник запустив suite з --no-restore: 15 passed, 0 failed.
- CLI викликає ScanAsync і обробляє JsonException; прибрано trailing whitespace у Program.cs. Окремі CLI normal/JSON runs ще pending. Рекомендовано integration commit; PR/merge не виконувалися.

## 2026-11-05 — diagnosis: ScanAsync лишився заглушкою

- Після повідомлення власника про failure прочитано scanner/Program і повторено suite: 14 passed, 1 failed із NotImplementedException.
- Program уже викликає await ScanAsync і обробляє JsonException, але тіло ScanAsync усе ще throw new NotImplementedException. Надано точну заміну методу; виправлення власником і green run ще pending.

## 2026-11-05 — ScanAsync red перевірено, надано integration implementation

- Помічник запустив test suite з --no-restore: 14 passed, 1 failed через NotImplementedException у ScanAsync — очікувана причина.
- Надано ScanAsync enrichment із evidence/sorting/cancellation та CLI await/JsonException handling. Некоректний manifest поки припиняє scan, без часткового success output. Власник ще має внести код і виконати green/CLI checks.

## 2026-11-05 — analyzer committed, підготовка integration test

- Local log підтвердив e5bd205 з package.json analyzer, поточна гілка manifest-analysis.
- Надано test-first контракт ScanAsync для ecosystem + Express із relative evidence та excluded invalid manifest. Stub/test ще вносить власник, CLI не змінено.

## 2026-11-05 — bounded reader підтверджено власником

- Власник коротко підтвердив успіх попереднього кроку; detailed green output не надано.
- Наступна інструкція: exact-size boundary та invalid-shape tests перед integration. Нові tests/validation ще не позначені виконаними.

## 2026-11-05 — size-limit red run перевірено

- Помічник запустив `dotnet test tests/Seism.Discovery.Spike.Tests --no-restore`: 10 total, 9 passed, 1 failed. Oversized valid JSON не викликає очікуваної IOException — потрібний red result підтверджено.
- Власнику надано заміну analyzer: bounded async read до 1 MiB + 1 byte, потім JSON parse із memory stream. Product code помічником не змінювався; green run ще pending.

## 2026-11-05 — реалізація Express reader, наступні boundary tests

- FileStream/JsonDocument analyzer і перейменований test file підтверджені читанням; власник повідомив про завершення попереднього кроку без detailed output.
- Надано наступні тести: negative findings, cancellation, valid oversized JSON. Обмеження 1 MiB запропоноване для spike; новий red run і реалізація ліміту ще pending. Product files помічник не змінював.

## 2026-11-05 — Express analyzer: підтверджено failing test

- Власник надав output: 5 попередніх tests passed, новий Express test failed із NotImplementedException; збірка обох projects успішна.
- Надано мінімальну реалізацію async JSON reader для dependencies/express. Реалізація й green run ще не підтверджені; malformed/oversized input, cancellation tests і CLI integration залишаються наступними кроками.

## 2026-11-05 — перехід до manifest-analysis

- Власник об'єднав PR #1 та підтвердив наступні підготовчі кроки; локально перевірено гілку manifest-analysis.
- Наступна інструкція — test-first контракт окремого package.json analyzer для Express у dependencies. Реалізація parser, запуск нового тесту та integration ще не виконані.

## 2026-11-04 — regression tests і рекомендована межа першої гілки

- Прочитано xUnit project і п'ять filesystem regression tests; власник підтвердив успіх запуску, помічник runner не запускав.
- Current-state/backlog актуалізовано. Рекомендовано завершувати first-discovery-spike після фіксації поточного scope та фінальної перевірки; package.json parsing винести в наступну гілку. PR/merge/commit/push не виконувалися.

## 2026-11-04 — recursion manual confirmation, regression tests planned

- Власник підтвердив роботу recursive scanner після переміщення ScanOptions.cs; files прочитано. Limits/cancellation ще не позначаються перевіреними.
- Наступний крок — xUnit project з 5 behavior tests на real temporary filesystem. Тести/залежності помічник не створював і не запускав.

## 2026-11-04 — diagnosis ScanOptions location

- Recursive scanner внесено власником, але ScanOptions.cs лежить у spikes/ замість project directory; причина CS0246 встановлена read-only inventory.
- Запуск --no-build після failed build використав попередній binary, тому recursion не позначена verified. Надано шлях переміщення й звичайний run для rebuild; product files помічником не змінено.

## 2026-11-04 — JSON підтверджено, план bounded traversal

- Власник підтвердив external JSON parse і commit; local log показав JSON commit 5c1caa5.
- Наступна інструкція: ScanOptions MaxDepth=10/MaxEntries=10000, recursive exclusions/reparse skipping/cancellation і deterministic paths. Implementation/verification ще pending.
- Для Git Bash JavaScript з ! передавати через single-quoted command argument. Нічого не змінювати в global history expansion settings заради перевірки.

## 2026-11-04 — JSON режим реалізовано власником

- Прочитано Program.cs із --json/System.Text.Json; власник підтвердив попередні normal/JSON/empty сценарії.
- Fixture commit 4bbc21c підтверджено local log; JSON code ще modified. Наступне — capture у ignored work/ і external parse; цієї перевірки ще не заявляємо.

## 2026-11-04 — mixed-root fixture перевірено

- Правильне розміщення package.json/requirements.txt/pom.xml/README підтверджене inventory; власник надав output трьох очікуваних hints.
- Refactor commit c863670 підтверджено local log. Fixture ще untracked.
- Наступний крок — optional JSON output без зміни discovery rules; поки це навчальна інструкція, code не змінювався.

## 2026-11-04 — refactor перевірено вручну

- Власник виправив List element type; valid/missing/nonexistent/no-manifest cases повторно дали очікуваний output після refactor.
- Current-state/backlog/roadmap актуалізовано; наступні кроки — refactor commit і mixed-root fixture для ще трьох ecosystem hints.
- Product code/fixture files у цьому кроці помічником не змінювалися, numeric exit codes окремо не виміряні.

## 2026-11-04 — diagnosis refactor і async правило

- Read-only перевірка знайшла причину CS0246/CS1503: `List<Technology>` замість `List<TechnologyFinding>` у введеному scanner. Надано одно-рядкове виправлення для власника; application code помічником не змінювався.
- Зафіксовано прохання враховувати appropriate async/await/CancellationToken; не підміняти async механічним Task.Run.
- Refactor поки build-failed, успіх повторних запусків не заявляється.

## 2026-11-04 — фіксація scanner і наступний refactor

- Перевірено scanner commit `5655c30`, roadmap/docs commit `b55b244` і branch tracking; власник підтвердив push.
- Наступний крок: TechnologyFinding + DiscoveryScanner, без зміни root-only scope; навчальна інструкція, не виконана реалізація.
- PR/merge відкладаються; product code цим кроком не змінено.

## 2026-11-04 — перша поведінка Discovery Spike

- Власник реалізував root-only manifest hints із path/args validation і evidence filename.
- Він надав очікувані outputs для valid C# project, missing argument і nonexistent folder; код прочитано, інші cases не оголошені перевіреними.
- Current-state/backlog/roadmap актуалізовано; pending no-manifest check і commits. Product code цим кроком не змінювався.

## 2026-11-04 — повна карта розробки

- Додано development-roadmap.md: 19 етапів E00–E18 з роботами, навчальними темами, gates, milestones, supported scope і optional expansion.
- Описано поточне місце E01, найближчі п’ять кроків і ранні runtime/telemetry/recovery viability checks.
- Узгоджено docs index, current-state, backlog, handoff і короткий календар; roadmap не є автоматичним дозволом на виконання всіх етапів. Product code не змінено.

## 2026-11-04 — старт Discovery Spike

- Власник створив console project net10.0 у `spikes/Seism.Discovery.Spike` і підтвердив `Hello, World!`.
- Перевірено template files і гілку `first-discovery-spike`; scanner implementation ще не внесено. Наступний навчальний крок — root-only manifest hints за explicit directory argument.

## 2026-11-04 — README і назви гілок

- Головний README скорочено до назви та короткого опису запланованого продукту.
- Назви гілок у правилах і прикладах — без префікса інструмента, зокрема `first-discovery-spike`.
- Актуалізовано current-state: user-reported .NET SDK 10.0.403, наявний Git repo і origin https://github.com/aemuw/Seism.git. Application code, нові branches, commits і push у цьому кроці не створювалися.

## 2026-11-04 — перенесення в Seism

- Назву Seism зафіксовано як вибір власника; ChaosLab лишається історичною назвою.
- Перенесено 36-розділовий дизайн і додано уточнення: Docker optional для target; managed Local Process profile; native supervisor/ownership потребують spike.
- Збережено пояснення polyglot boundaries, Redis/RabbitMQ roles, optional AI/Roslyn/extensions, оцінку/academic context і competitor sources.
- Додано portable handoff, current state, decision log, roadmap/backlog, collaboration і maintenance rules, AGENTS.md.
- Створено Windows setup та existing-folder GitHub workflow; read-only inventory показав .NET SDK 9, а .NET 10 ще потрібен.
- Створено сусідні папки для записки й методичок. Git initialization, remote creation, push, dependencies installation і application implementation не виконувалися.

Ця історія фіксує зміни документів. Product test/benchmark success не заявляється.
