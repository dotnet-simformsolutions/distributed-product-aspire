using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductAspirePOC.ApiService.Data;
using ProductAspirePOC.Shared.Models;

namespace ProductAspirePOC.ApiService.Controller
{
  // This controller handles all the CRUD operations for Products.
  [Route("api/[controller]")]
  [ApiController]
  public class ProductsController : ControllerBase
  {
    private readonly ApplicationDbContext _context;

    // Constructor that receives ApplicationDbContext via Dependency Injection.
    public ProductsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
      return await _context.Products.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
      var product = await _context.Products.FindAsync(id);

      if (product == null)
      {
        return NotFound();
      }

      return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(ProductDto productDto)
    {
      if (productDto == null)
      {
        return BadRequest();
      }

      var product = new Product
      {
        ProductName = productDto.ProductName,
        ProductDescription = productDto.ProductDescription,
        Category = productDto.Category ?? "",
        Price = productDto.Price
      };

      _context.Products.Add(product);
      await _context.SaveChangesAsync();

      return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditProduct(int id, ProductDto productDto)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
      {
        return NotFound();
      }

      product.ProductName = productDto.ProductName;
      product.ProductDescription = productDto.ProductDescription;
      product.Category = productDto.Category;
      product.Price = productDto.Price;

      await _context.SaveChangesAsync();

      return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
      {
        return NotFound();
      }

      _context.Products.Remove(product);
      await _context.SaveChangesAsync();

      return Ok();

    }
  }
}
