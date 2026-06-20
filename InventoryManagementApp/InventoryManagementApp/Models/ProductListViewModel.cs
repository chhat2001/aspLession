using InventoryManagementApp.Models;

namespace InventoryManagementApp.ViewModels
{
    // View model for listing products with filtering and pagination
    public class ProductListViewModel
    {
        public IEnumerable<Product> Products { get; set; }

        // Filtering properties
        public string? SearchName { get; set; }
        public int? SelectedCategoryId { get; set; }
        public int? SelectedSupplierId { get; set; }

        // Dropdown lists for filter options
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Supplier> Suppliers { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}