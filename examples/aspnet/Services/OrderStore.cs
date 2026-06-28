using System.Text.Json;
using System.Text.Json.Nodes;

namespace HuginCloudLink.Services;

public static class OrderStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static IReadOnlyList<OrderSummaryItem> ListOpenOrders()
    {
        var mode = Environment.GetEnvironmentVariable("CLS_DEMO_MODE") ?? "default";
        if (mode == "empty")
            return [];

        var indexPath = Path.Combine(DataPaths.Orders, "index.json");
        if (!File.Exists(indexPath))
            return [];

        var json = File.ReadAllText(indexPath);
        var orders = JsonSerializer.Deserialize<List<OrderSummaryItem>>(json) ?? [];
        return mode == "single" && orders.Count > 0 ? [orders[0]] : orders;
    }

    public static JsonObject? GetDetail(string orderId)
    {
        var path = Path.Combine(DataPaths.Orders, $"order-{orderId}.json");
        if (!File.Exists(path))
            return null;

        return JsonNode.Parse(File.ReadAllText(path))?.AsObject();
    }

    public static void SaveResult(string orderId, OrderResultRequest body)
    {
        var path = Path.Combine(DataPaths.Orders, $"result-{orderId}.json");
        Directory.CreateDirectory(DataPaths.Orders);
        File.WriteAllText(path, JsonSerializer.Serialize(body, JsonOptions));
    }

    public static string SaveSale(JsonNode body)
    {
        var title = body["documentTitle"]?.GetValue<string>()
            ?? body["saleType"]?.GetValue<string>()
            ?? "sale";
        var safeName = string.Concat(title.Select(c =>
            char.IsLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_'));
        if (string.IsNullOrWhiteSpace(safeName))
            safeName = "sale";

        Directory.CreateDirectory(DataPaths.Sales);
        var path = Path.Combine(DataPaths.Sales, $"{safeName}.json");
        File.WriteAllText(path, body.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        return safeName;
    }

    public record OrderSummaryItem(string OrderId, string OrderTitle, string Amount);
}
