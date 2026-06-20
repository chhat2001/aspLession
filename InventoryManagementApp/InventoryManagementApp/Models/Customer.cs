using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApp.Models
{
    public class Customer
    {
        public class Customer
        {
            public int CustomerId { get; set; }
            [Required, StringLength(100)]
            public string Name { get; set; }
            [Required, StringLength(100)]
            public string Email { get; set; }
            // Navigation
            public List<Order> Orders { get; set; }
        }
    }
}
