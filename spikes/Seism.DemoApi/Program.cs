using System.Net.Http.Json;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("price-service", client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:5111/");
    client.Timeout = TimeSpan.FromSeconds(2);
});

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy"
}));

app.MapGet("/api/quote", GetQuoteAsync);

app.Run();

static async Task<IResult> GetQuoteAsync(
    IHttpClientFactory clientFactory,
    CancellationToken cancellationToken)
{
    using HttpClient client =
        clientFactory.CreateClient("price-service");

    try
    {
        PriceResponse? price = await client.GetFromJsonAsync<PriceResponse>(
            "api/price",
            cancellationToken);

        if (price is null)
        {
            return Results.Problem(
                title: "Сервіс цін повернув порожню відповідь.",
                statusCode: StatusCodes.Status502BadGateway);
        }

        return Results.Ok(price);
    }
    catch (OperationCanceledException)
        when (!cancellationToken.IsCancellationRequested)
    {
        return Results.Problem(
            title: "Перевищено час очікування сервісу цін.",
            statusCode: StatusCodes.Status504GatewayTimeout);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            title: "Помилка звернення до сервісу цін.",
            statusCode: StatusCodes.Status502BadGateway);
    }
    catch (JsonException)
    {
        return Results.Problem(
            title: "Сервіс цін повернув некоректний JSON.",
            statusCode: StatusCodes.Status502BadGateway);
    }
}

public sealed record PriceResponse(decimal Price, string Currency);