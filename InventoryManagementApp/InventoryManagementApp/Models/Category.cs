using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApp.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }          // Primary Key
        public string Name { get; set; }             // Category Name
        public string Description { get; set; }      // Optional description
        // Navigation property to related Products
        public ICollection<Product> Products { get; set; }
    }
}
