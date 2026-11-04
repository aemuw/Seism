# Перший failure/observation spike

Статус: навчальний throwaway spike, погоджений власником у чаті; код власник вносить поетапно. Це початок E03, не завершення його telemetry/native recovery gates.

## Підтверджені результати 2026-11-05

- Stub і Demo API baseline: live HTTP 200 та очікувані JSON bodies перевірені власником і помічником.
- Manual outage: health DemoApi=200, quote=504; після restart stub quote=200 без restart DemoApi.
- Bounded synthetic HTTP fault: stub=500, quote=502, після expiry quote=200.
- Runner user output: 3 baseline 200 → verified stub 500 → downstream 502 → recovery 200 → reset success → exit 0.
- Ctrl+C user output: canceled під час recovery → reset success → exit 130; наступний quote=200.
- Не перевірені crash/cleanup-failure/recovery-timeout cases, exact recovery time; немає OTel, structured report, architecture graph або native process ownership. Ця гілка — завершений tiny HTTP spike, не весь E03.

## Мінімальний сценарій

Два ASP.NET Core застосунки на loopback без обов'язкового Docker:

`Demo API → HTTP Dependency Stub`

Stub імітує зовнішній HTTP сервіс. Спочатку normal response, далі керована тимчасова помилка або затримка, потім normal response. Demo API викликає stub через HttpClient. Початкове вимірювання — HTTP status/duration; OpenTelemetry і workload додаються окремим кроком. Простий timer не є distributed tracing або доказом причинності.

## Послідовність

1. `spikes/Seism.DependencyStub`: empty web template net10.0, health та GET /api/price на 127.0.0.1:5111. Перевірити curl.
2. `spikes/Seism.DemoApi`: HTTP виклик stub через HttpClient, timeout та cancellation, окремий loopback port.
3. Repeatable baseline requests і спостереження status/duration.
4. Обмежений за часом режим помилки stub; явне повернення normal і перевірка recovery. Немає host/process/network mutation.
5. Визначити, що доведено; додати OTel/workload та fault receipt у наступних ітераціях.

## Обмеження та критерії

- Два .NET targets обрано для простоти першої перевірки; це не обмеження polyglot product design.
- Stub injection демонструє керовану HTTP-відмову, не доводить можливість впливати на довільний зовнішній сервіс.
- Лише loopback/dev target. Немає production, arbitrary shell, background agent або глобальних змін мережі.
- Gate першого кроку: /health повертає healthy, /api/price повертає JSON із price/currency. Власник розуміє port, endpoint і запуск web process.
- Gate повного tiny spike: baseline → failure → recovery з виміряними статусами/часом; повний E03 ще вимагає telemetry та native ownership/recovery proof.
