namespace ProductMannagementApp.Models;

public class ProductListViewModel
{
    public IEnumerable<Product> Products { get; set; } = new List<Product>();
    public string SearchName { get; set; } = string.Empty;
    public int? SelectedCategoryId { get; set; }
    public int? SelectedSupplierId { get; set; }
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public IEnumerable<Supplier> Suppliers { get; set; } = new List<Supplier>();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
}