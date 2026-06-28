using System.Text.Json;
using System.Text.Json.Nodes;
using HuginCloudLink.Models;
using HuginCloudLink.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var cloudLink = builder.Configuration.GetSection("CloudLink");
var apiKey = Environment.GetEnvironmentVariable("CLS_API_KEY")
    ?? cloudLink["ApiKey"]
    ?? "demo-secret-key";
var basePath = (Environment.GetEnvironmentVariable("CLS_BASE_PATH")
    ?? cloudLink["BasePath"]
    ?? "/hugin/v1").TrimEnd('/');
var settingsHash = cloudLink["SettingsHash"] ?? "1234567890abcdef";

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

var api = app.MapGroup(basePath);

api.MapGet("/orders", (
    HttpContext http,
    [FromHeader(Name = "X-ApiKey")] string? xApiKey,
    [FromHeader(Name = "X-Settings-Hash")] string? settingsHashHeader) =>
{
    if (!IsAuthorized(xApiKey, apiKey, http, out var unauthorized))
        return unauthorized!;

    var orders = OrderStore.ListOpenOrders();
    var hash = settingsHashHeader ?? settingsHash;

    if (orders.Count == 0)
    {
        return Results.Json(new
        {
            status = "SUCCESS",
            error = new
            {
                code = "ERR_NO_ORDER",
                title = "Sipariş yok",
                description = "Sistemde cihaza uygun sipariş bulunmuyor."
            },
            metadata = Meta(http, "/orders")
        }, statusCode: 204);
    }

    return Results.Ok(new
    {
        status = "SUCCESS",
        data = new
        {
            orders = orders.Select(o => new { orderId = o.OrderId, orderTitle = o.OrderTitle, amount = o.Amount })
        },
        metadata = new { timestamp = UtcNow(), settingsHashValue = hash }
    });
});

api.MapGet("/orders/{orderId}", (HttpContext http, string orderId, [FromHeader(Name = "X-ApiKey")] string? xApiKey) =>
{
    if (!IsAuthorized(xApiKey, apiKey, http, out var unauthorized))
        return unauthorized!;

    var detail = OrderStore.GetDetail(orderId);
    if (detail is null)
    {
        return Results.Json(new
        {
            status = "NOT FOUND",
            error = new
            {
                code = "ERR_NO_ORDER",
                title = "Sipariş yok",
                description = "Sipariş numarasına ait sipariş bulunamadı."
            },
            metadata = Meta(http, $"/orders/{orderId}")
        }, statusCode: 404);
    }

    return Results.Ok(new { status = "SUCCESS", data = detail, metadata = Meta(http) });
});

api.MapPost("/orders/{orderId}/result", async (
    HttpContext http,
    string orderId,
    [FromHeader(Name = "X-ApiKey")] string? xApiKey) =>
{
    if (!IsAuthorized(xApiKey, apiKey, http, out var unauthorized))
        return unauthorized!;

    var body = await JsonSerializer.DeserializeAsync<OrderResultRequest>(
        http.Request.Body,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    if (body is not null)
        OrderStore.SaveResult(orderId, body);

    return Results.Ok(new { status = "SUCCESS", metadata = Meta(http, $"/orders/{orderId}/result") });
});

api.MapPost("/sales", async (HttpContext http, [FromHeader(Name = "X-ApiKey")] string? xApiKey) =>
{
    if (!IsAuthorized(xApiKey, apiKey, http, out var unauthorized))
        return unauthorized!;

    var body = await JsonNode.ParseAsync(http.Request.Body);
    if (body is not null)
        OrderStore.SaveSale(body);

    var confirmation = $"{Guid.NewGuid()}-{Guid.NewGuid():N}"[..36];
    return Results.Ok(new
    {
        status = "SUCCESS",
        data = new { confirmationCode = confirmation },
        metadata = new { timestamp = UtcNow() }
    });
});

app.Run();

static bool IsAuthorized(string? key, string expected, HttpContext http, out IResult? result)
{
    if (!string.IsNullOrEmpty(key) && key == expected)
    {
        result = null;
        return true;
    }

    result = Results.Json(new
    {
        status = "ERROR",
        error = new
        {
            code = "PASSWORD_NOT_ACCEPTED",
            title = "Şifre hatalı",
            description = "Şifre hatalı"
        },
        metadata = Meta(http)
    }, statusCode: 401);
    return false;
}

static string UtcNow() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

static object Meta(HttpContext http, string? instance = null)
{
    if (instance is not null)
        return new { instance, timestamp = UtcNow() };
    return new { timestamp = UtcNow() };
}
