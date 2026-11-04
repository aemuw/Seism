var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy"
}));

app.MapGet("/api/price", () => Results.Ok(new
{
    price = 100,
    currency = "UAH"
}));

app.Run();