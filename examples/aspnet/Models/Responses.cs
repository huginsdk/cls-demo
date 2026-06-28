namespace HuginCloudLink.Models;

public record OrderSummary(string OrderId, string OrderTitle, string Amount);

public record OrderResultRequest(string Code, string Title, string Description);

public record ApiError(string Code, string Title, string Description);

public record Metadata(string Timestamp, string? Instance = null, string? SettingsHashValue = null);

public record ErrorResponse(string Status, ApiError Error, Metadata Metadata);

public record SuccessResponse<T>(string Status, T Data, Metadata Metadata);

public record OrderListData(List<OrderSummary> Orders);

public record SaleConfirmationData(string ConfirmationCode);
