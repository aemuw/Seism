# GitHub: від наявної папки до першого push

Дата: 2026-11-04. Git — локальна історія; GitHub — remote hosting. Репозиторій ще не створено/не під’єднано цією роботою.

## 1. Створити remote repository

На GitHub створити новий repository з ім’ям `Seism`. Рекомендовано private на час навчальної розробки. Description: `Architecture-aware resilience testing for polyglot systems`.

**Не додавати** на GitHub README, .gitignore або license при створенні: наші файли вже є локально, і remote має залишитися порожнім. Ліцензію оберемо окремо; private repository не дорівнює open-source license.

Скопіювати HTTPS URL зі сторінки repository. Це буде адреса виду `https://github.com/ВАШ-АКАУНТ/Seism.git`; у командах нижче замінити placeholder власною адресою.

## 2. Працювати саме в Seism

Відкрити Seism у VS Code або перейти в PowerShell:

```powershell
Set-Location -LiteralPath 'D:\college\по спеціальності\alma mater main\Seism'
Get-Location
```

Перевірити, що це **Seism**, а не батьківська папка диплома. `Дипломна документація` і `Методичні матеріали` мають залишитися поруч, поза code repo.

Оскільки Seism вже непорожня, **не виконувати `git clone ... Seism` тут** і не створювати вкладений Seism/Seism. Для цього першого комп’ютера використовуємо init + remote. Clone потрібен на іншому комп’ютері або в новій порожній location.

## 3. Ініціалізація й author identity

```powershell
git init -b main
git config --get user.name
git config --get user.email
```

Якщо ім’я/email не налаштовані або потрібні інші для цього repo, задати **локально** реальні значення:

```powershell
git config user.name "ВАШЕ ІМ'Я"
git config user.email "ВАШ GITHUB EMAIL АБО NOREPLY EMAIL"
```

Це placeholders, не виконувати дослівно. Email у commit може бути публічним після публікації repo; можна використати власний GitHub-provided noreply address. Не вводити token замість email/password у файли repo.

## 4. Перевірити й зробити перший commit

```powershell
git status
git add README.md AGENTS.md .gitignore .gitattributes docs
git diff --cached --stat
git diff --cached
git commit -m "docs: establish Seism project context and development workflow"
```

`add` готує зміни; `diff --cached` показує, що саме увійде; `commit` створює локальну точку історії. На цьому етапі в commit тільки документація й repo hygiene, не application code. Якщо серед staged files з’явились secrets або сторонні матеріали — не commit, спочатку розібратися.

## 5. Під’єднати GitHub і відправити

```powershell
git remote add origin https://github.com/ВАШ-АКАУНТ/Seism.git
git remote -v
git push -u origin main
```

Замінити URL. При HTTPS sign-in використовувати browser/credential manager або підтримуваний GitHub спосіб; звичайний account password не є Git HTTPS token. Якщо бачиш `origin already exists`, не видаляти його навмання: перевірити `git remote -v`. Якщо remote не порожній/rejected push — не робити force push; спочатку розібрати різницю.

Відкрити GitHub і перевірити README/docs. Це є підтвердженням remote setup, якого нині ще немає.

## Щоденний простий workflow

Одна невелика задача → пояснення → зміна → перевірка → docs → commit. Для feature-етапів рекомендуємо короткі branches `codex/<task>` у роботі цього помічника; інший узгоджений branch naming допускається. PR корисний для огляду diff, але не потрібен на кожну орфографічну правку. Не створювати складний GitFlow для одного студента.

```powershell
git status
git switch -c codex/first-discovery-spike
```

Подальші commit/push робити після конкретної готової зміни. Перед початком із різних комп’ютерів перевіряти remote updates і uncommitted work; не `pull` поверх незрозумілих локальних змін.

## На іншій машині

У батьківській папці, де ще немає Seism:

```powershell
git clone https://github.com/ВАШ-АКАУНТ/Seism.git
Set-Location -LiteralPath './Seism'
```

Прочитати docs/context/handoff.md. Clone переносить committed code/docs; не переносить .env, installed SDK, credentials, локальні DB або uncommitted files.

Офіційний workflow для локальних файлів: [GitHub: adding locally hosted code](https://docs.github.com/en/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github).
