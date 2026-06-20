using System.ComponentModel.DataAnnotations;

namespace ProductMannagementApp.Models;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
}