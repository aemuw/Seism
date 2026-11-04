using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const int faultDurationSeconds = 15;
long failureUntilTimestamp = 0;

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy"
}));

app.MapGet("/api/price", GetPrice);

app.MapPost("/faults/http-500", () =>
{
    long deadline = Stopwatch.GetTimestamp()
        + faultDurationSeconds * Stopwatch.Frequency;

    Interlocked.Exchange(ref failureUntilTimestamp, deadline);

    return Results.Ok(new
    {
        fault = "http-500",
        durationSeconds = faultDurationSeconds
    });
});

app.MapPost("/faults/reset", () =>
{
    Interlocked.Exchange(ref failureUntilTimestamp, 0);

    return Results.Ok(new
    {
        status = "normal"
    });
});

app.Run();

IResult GetPrice()
{
    long deadline = Interlocked.Read(ref failureUntilTimestamp);

    if (Stopwatch.GetTimestamp() < deadline)
    {
        return Results.StatusCode(
            StatusCodes.Status500InternalServerError);
    }

    return Results.Ok(new
    {
        price = 100,
        currency = "UAH"
    });
}