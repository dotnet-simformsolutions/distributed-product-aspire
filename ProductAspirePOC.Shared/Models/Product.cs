using Microsoft.EntityFrameworkCore;

namespace ProductAspirePOC.Shared.Models
{
  // Represents the main Product entity used in the application.
  public class Product
  {
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public string ProductDescription { get; set; } = "";
    public string Category { get; set; } = "";

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public DateTime UpdatedAt { get; set; }
  }
}
