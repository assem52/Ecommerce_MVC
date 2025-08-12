using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Ecommerce.Models;

public class Product
{
    public int Id { get; set; }
    [Required]
    [MaxLength(30)]
    public string? Name { get; set; }
    public string? Description { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Required]
    public Category? Category { get; set; }
    [Required]
    public string? imagePath { get; set; } 
    // Nullable FK to allow null CategoryId
    public int? CategoryId { get; set; }
}
