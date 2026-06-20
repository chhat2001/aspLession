namespace InventoryManagementApp.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }          // Primary Key
        public string Name { get; set; }             // Supplier Name
        public string ContactEmail { get; set; }     // Email address for contact
        public string PhoneNumber { get; set; }      // Contact phone number
        // Navigation property to related Products
        public ICollection<Product> Products { get; set; }
    }
}
