namespace ProductMannagementApp.Models;

public class ProductImportViewModel
{
    public IFormFile? FileUpload { get; set; }
    public List<ProductImportResult> ImportResults { get; set; } = new();
}