using OfficeOpenXml.Export.HtmlExport.StyleCollectors.StyleContracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required, StringLength(20)]
        public string OrderNumber { get; set; }
        // Foreign Key to Customer
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        // Navigation
        public List<OrderItem> OrderItems { get; set; }
        // Optional convenience property to sum order details
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        [Required]
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
    }
}
