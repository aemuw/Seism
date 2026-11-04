# Execution profiles: Docker і звичайні процеси

Оновлено: 2026-11-04. Вимога **Docker дозволений, але не обов’язковий для тестованого проєкту** — user-confirmed. Деталі реалізації нижче recommended/open до spike. Це authoritative уточнення до первинного Compose-first дизайну.

## Дві незалежні осі

1. **Target runtime:** Docker/Compose або звичайний процес/зовнішній endpoint.
2. **Seism deployment:** як ми запускаємо Control Plane, storage, telemetry і Agent.

Можна запускати PostgreSQL/Prometheus/Jaeger для Seism через Docker, а Java/.NET target — нативно. Це відповідає вимозі власника. Вимога повністю відсутнього Docker на всій машині наразі не ставилася. Так само не потрібно видаляти Compose support.

## Profiles і мінімальний scope

| Profile | Discovery | Execution | MVP status |
|---|---|---|---|
| Docker/Compose | Compose/config + Docker inventory + OTel | Allowlisted containers, proxy routes | Початковий детальний дизайн; ще не реалізовано |
| Managed local process | Explicit launch manifest + manifests/config + OTel | Лише процеси, які Agent сам запустив для test session | Додано до дипломного плану; потрібен spike |
| Existing unmanaged process | Endpoint/OTel/config і read-only hints | Без kill/restart невідомих processes | Observation/proxy scope; arbitrary attach mutation відкладено |
| Remote host | Agent поруч із target | Та сама capability model | Після local profiles |

Windows — primary development host. Compose profile використовує Linux containers; native profile спочатку перевіряємо на Windows із .NET demo. Linux managed-process parity і macOS не заявляти verified без тестів.

## Launch contract, концептуально

```yaml
apiVersion: seism/v1alpha1
environment: local-process-demo
resources:
  - id: checkout-api
    runtime: process
    executable: dotnet
    arguments: [run, --no-build, --project, demo/Checkout.Api]
    workingDirectory: .
    healthUrl: http://127.0.0.1:5080/health
    environment:
      ASPNETCORE_URLS: http://127.0.0.1:5080
    allowedFaults: [process.stop, process.restart]
```

Це ескіз design contract, не готовий supported parser чи command. Production token/connection password сюди не вписувати; credentials через secret refs. Для repeatable measurement бажано запускати заздалегідь зібраний binary, а не compiler/watch server; наведений `dotnet run --no-build` тільки пояснює ідею.

Executable, argument vector і working directory задаються явно й схвалюються як launch profile. Немає shell string execution, `eval`, arbitrary remote shell або підстановки неперевіреного тексту в команду. Scan не запускає source code. Запуск target — окрема явна дія.

## Identity, ownership і cleanup

- Logical identity: environment + declared service ID. Deployment identity: session ID + host ID + PID + process creation time + executable identity; PID окремо недостатній через reuse.
- Agent зберігає launch receipt, parent/child ownership і stdout/stderr refs; не логувати env secrets.
- Process tree control — окрема OS-specific capability. На Windows дослідити Job Objects; на Linux process groups/supervisor. Не оголошувати їх готовими чи еквівалентними.
- Stop/restart тільки власного session target і дозволеного process tree. Ніякого «kill усіх dotnet/java» або будь-якого процесу на знайденому port.
- Exclusive operational control під час run потрібний і тут: не перезапускати target руками паралельно з агентом.
- Fault stop/restart відрізняється від завершення всієї session. Receipt визначає, чи потрібно відновити сервіс; cleanup session не повинен помилково підняти вже навмисно завершений target.
- Unknown/reused PID, changed binary/launch profile, external owner change → conflict, не blind restart.

## Supervisor: ще не доведений технічний вибір

Docker `restart: always` не перезапускає нативний Windows Agent. In-process watchdog гине разом із process. Для supported native crash-recovery profile потрібні persistent journal + зовнішній supervisor із перевіреним restart/startup-cleanup.

На Windows кандидат — .NET Worker як Windows Service з recovery policy; на Linux — systemd unit. Це recommended напрям, а не встановлений сервіс. Supervisor installation/permissions, child-tree lifecycle при crash і відновлення перевіряються у spike. Do not claim той самий ≤30 s bound до фактичного тесту. Якщо Agent запущений просто в terminal, profile позначається development mode з обмеженою crash-recovery capability; його не можна видавати за повний recovery acceptance pass.

Proxy fault removal після Agent crash теж потребує supervisor/recovery; DB у Docker чи live API не є автоматичним cleanup. Control Plane не дозволяє небезпечний plan, якщо потрібний recovery capability unavailable.

## Protocol і telemetry capabilities

HTTP/TCP proxies працюють із managed routes незалежно від container/process. Для target без Docker користувач/launch profile задає URL/connection endpoint через proxy. Потрібно перестворити pooled connections і довести проходження traffic перед injection.

OTel labels environment/session/service/run bindings такі самі, як у основному дизайні. Source/config rules не залежать від execution profile. Process/container CPU metrics мають різні adapters та semantic labels; не порівнювати їх як однакові вимірювання без нормалізації.

DB/cache/broker на host або зовнішній машині можна спостерігати й перевіряти через approved route. Зупиняти чужий PostgreSQL system service або shared broker як fallback до відсутнього Docker заборонено в MVP. Повний node outage потребує окремого дозволеного runtime/service adapter; edge unavailability через proxy доступніша й краще ізольована.

## Приймальні перевірки native spike

1. Seism Agent запускає .NET demo як managed process без target Dockerfile/Compose.
2. Ідентифікує instance і health, отримує baseline/workload та OTel.
3. Безпечно stop/restart лише власного process tree; не зачіпає unrelated process.
4. Застосовує HTTP/TCP fault через configured route і прибирає його.
5. Перевіряє business recovery окремо від PID existence.
6. Перевіряє duplicate commands, PID reuse/conflict, canceled run, Control Plane disconnect.
7. Перевіряє Agent crash/restart за обраного supervisor і фіксує реальний recovery bound; terminal-only обмеження записуються окремо.

Після spike оновити readiness matrix/roadmap, не тільки цей текст. Підтримку процесів не називати безкоштовним доповненням: це додаткова OS-specific робота, яку компенсуємо меншим scope UI/source/K8s.
