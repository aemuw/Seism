using System.Diagnostics;
using System.Net;

using var cancellation = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

using var demo = new HttpClient
{
    BaseAddress = new Uri("http://127.0.0.1:5112/"),
    Timeout = TimeSpan.FromSeconds(5)
};

using var stub = new HttpClient
{
    BaseAddress = new Uri("http://127.0.0.1:5111/"),
    Timeout = TimeSpan.FromSeconds(5)
};

bool cleanupRequired = false;
int exitCode = 0;

try
{
    for (int number = 1; number <= 3; number++)
    {
        RequireStatus(
            await ObserveAsync(
                demo, "api/quote", "baseline", cancellation.Token),
            HttpStatusCode.OK);
    }

    Console.WriteLine("Phase: activate fault");

    //відмічаємо намір до POST: сервер може застосувати відмову,
    //навіть якщо відповідь до Runner не дійде
    cleanupRequired = true;

    using (HttpResponseMessage activation = await stub.PostAsync(
        "faults/http-500",
        content: null,
        cancellationToken: cancellation.Token))
    {
        RequireStatus(activation.StatusCode, HttpStatusCode.OK);
    }

    RequireStatus(
        await ObserveAsync(
            stub, "api/price", "verify fault", cancellation.Token),
        HttpStatusCode.InternalServerError);

    RequireStatus(
        await ObserveAsync(
            demo, "api/quote", "verify impact", cancellation.Token),
        HttpStatusCode.BadGateway);

    Console.WriteLine("Phase: wait for automatic recovery");

    using var recovery =
        CancellationTokenSource.CreateLinkedTokenSource(cancellation.Token);

    recovery.CancelAfter(TimeSpan.FromSeconds(25));

    while (true)
    {
        HttpStatusCode status = await ObserveAsync(
            demo, "api/quote", "recovery", recovery.Token);

        if (status == HttpStatusCode.OK)
        {
            break;
        }

        RequireStatus(status, HttpStatusCode.BadGateway);

        await Task.Delay(
            TimeSpan.FromSeconds(1),
            recovery.Token);
    }

    Console.WriteLine("Automatic recovery observed.");
}
catch (OperationCanceledException)
{
    bool canceledByUser = cancellation.IsCancellationRequested;

    Console.Error.WriteLine(canceledByUser
        ? "Запуск скасовано."
        : "Перевищено час очікування запиту або відновлення.");

    exitCode = canceledByUser ? 130 : 2;
}
catch (Exception exception)
    when (exception is HttpRequestException or InvalidOperationException)
{
    Console.Error.WriteLine($"Experiment failed: {exception.Message}");
    exitCode = 1;
}
finally
{
    if (cleanupRequired)
    {
        Console.WriteLine("Phase: cleanup");

        //незалежний token: Ctrl+C не повинен скасувати reset
        using var cleanup =
            new CancellationTokenSource(TimeSpan.FromSeconds(5));

        try
        {
            using HttpResponseMessage reset = await stub.PostAsync(
                "faults/reset",
                content: null,
                cancellationToken: cleanup.Token);

            RequireStatus(reset.StatusCode, HttpStatusCode.OK);

            Console.WriteLine("Cleanup succeeded.");
        }
        catch (Exception exception)
            when (exception is HttpRequestException
                or OperationCanceledException
                or InvalidOperationException)
        {
            Console.Error.WriteLine($"Cleanup failed: {exception.Message}");
            exitCode = 3;
        }
    }
}

if (exitCode == 0)
{
    Console.WriteLine("Experiment passed.");
}

return exitCode;

static async Task<HttpStatusCode> ObserveAsync(
    HttpClient client,
    string path,
    string phase,
    CancellationToken cancellationToken)
{
    var stopwatch = Stopwatch.StartNew();

    using HttpResponseMessage response = await client.GetAsync(
        path,
        HttpCompletionOption.ResponseHeadersRead,
        cancellationToken);

    stopwatch.Stop();

    Console.WriteLine(
        $"{phase} | HTTP {(int)response.StatusCode} | "
        + $"{stopwatch.Elapsed.TotalMilliseconds:F1} ms");

    return response.StatusCode;
}

static void RequireStatus(
    HttpStatusCode actual,
    HttpStatusCode expected)
{
    if (actual != expected)
    {
        throw new InvalidOperationException(
            $"Очікувався HTTP {(int)expected}, отримано {(int)actual}.");
    }
}