# Історія змін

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
