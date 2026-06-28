namespace HuginCloudLink.Services;

public static class DataPaths
{
    public static string Root =>
        Environment.GetEnvironmentVariable("CLS_DATA_DIR")
        ?? Path.GetFullPath(Path.Combine(AppContext.ContentRootPath, "..", "..", "data"));

    public static string Orders => Path.Combine(Root, "orders");
    public static string Sales => Path.Combine(Root, "sales");
}
