# Перший failure/observation spike

Статус: навчальний throwaway spike, погоджений власником у чаті; код власник вносить поетапно. Це початок E03, не завершення його telemetry/native recovery gates.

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
