namespace ProductMannagementApp.Models;

public class ProductImportResult
{
    public string ProductName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}