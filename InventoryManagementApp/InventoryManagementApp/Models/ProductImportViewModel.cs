namespace InventoryManagementApp.ViewModels
{
    // View model for importing products from an Excel file
    public class ProductImportViewModel
    {
        // The uploaded Excel file (.xlsx)
        public IFormFile FileUpload { get; set; }

        // Message for overall import status
        public string Message { get; set; }

        // Detailed results of processing each product row
        public List<ProductImportResult> ImportResults { get; set; } = new List<ProductImportResult>();
    }
}