using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementApp.Models
{
    public class Product
    {

        public int ProductId { get; set; }  // Primary Key
        [Required]
        [StringLength(100)]
        public string Name { get; set; }    // Product Name
        public string? Description { get; set; } // Product Description
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }  // Product Price
        [Required]
        [Range(0, 100000, ErrorMessage = "Quantity cannot be Negative Number")]
        public int Quantity { get; set; }   // Quantity in Stock
        [Required]
        [StringLength(50)]
        public string Brand { get; set; }   // Product Brand
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
        public decimal DiscountPercentage { get; set; }  // Discount Percentage
        [Required]
        [StringLength(50)]
        public string SKU { get; set; }     // Stock Keeping Unit
        public bool IsActive { get; set; }  // Active status
        // Foreign Key and Navigation for Category
        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        // Foreign Key and Navigation for Supplier
        [Required]
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }
    }
}
