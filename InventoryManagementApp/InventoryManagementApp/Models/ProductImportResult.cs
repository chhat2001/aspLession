namespace InventoryManagementApp.ViewModels
{
    // Contains the result for each product row processed during import
    public class ProductImportResult
    {
        public string ProductName { get; set; }
        public bool Success { get; set; }
        // If not processed, this message will hold the validation errors or exception details
        public string Message { get; set; }
    }
}