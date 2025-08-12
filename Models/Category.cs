using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models;

public class Category
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    
    // Navigation property for related products
    public ICollection<Product>? Products { get; set; } = new HashSet<Product>();
}
