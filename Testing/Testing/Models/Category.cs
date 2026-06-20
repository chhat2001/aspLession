using System.ComponentModel.DataAnnotations;

namespace Testing.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public string Status { get; set; } = "Active";

        // Navigation Property (One Category -> Many Products)
        public ICollection<Product>? Products { get; set; }
    }
}
