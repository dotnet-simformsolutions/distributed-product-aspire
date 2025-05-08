using Microsoft.EntityFrameworkCore;
using ProductAspirePOC.Shared.Models;

namespace ProductAspirePOC.ApiService.Data
{
  // ApplicationDbContext.cs - Entity Framework Core DB context for managing Products
  public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
  {
    public DbSet<Product> Products { get; set; }
  }
}
