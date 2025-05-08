using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ProductAspirePOC.Shared.Models
{
  // DTO (Data Transfer Object) for transferring product data between layers or services.
  public class ProductDto
  {
    [Required(ErrorMessage = "Product Name is required")]
    public string ProductName { get; set; } = "";

    public string ProductDescription { get; set; } = "";

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = "";

    [Precision(18, 2)]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
  }
}
