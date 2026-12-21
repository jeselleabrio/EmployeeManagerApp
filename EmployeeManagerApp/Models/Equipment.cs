using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "500000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Price must be between 1 and 500,000.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
}
