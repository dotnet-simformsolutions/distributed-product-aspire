using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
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
    private readonly IDistributedCache _cache;
    private readonly bool _cacheEnabled;

    // Constructor that receives ApplicationDbContext via Dependency Injection.
    public ProductsController(ApplicationDbContext context, IDistributedCache cache, IConfiguration config)
    {
      _context = context;
      _cache = cache;
      _cacheEnabled = config.GetValue<bool>("CacheEnabled", true);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
      return await _context.Products.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
      var cacheKey = $"product_{id}";
      Product? product = null;

      // Try to get product from cache (only if caching is enabled)
      if (_cacheEnabled)
      {
        try
        {
          var cachedProduct = await _cache.GetStringAsync(cacheKey);

          if (!string.IsNullOrEmpty(cachedProduct))
          {
            product = System.Text.Json.JsonSerializer.Deserialize<Product>(cachedProduct);
            if (product != null)
              return Ok(product); // Only return if cache hit and deserialization succeeded
          }
        }
        catch (Exception ex)
        {
          // Log the cache failure, but always proceed to DB fetch
          Console.Error.WriteLine($"[Cache Error] Failed to read from cache: {ex.Message}");
        }
      }

      // Always proceed to DB fetch if cache fails or is a miss
      product = await _context.Products.FindAsync(id);
      if (product == null)
        return NotFound();

      // Try to store in cache, but don’t let it block response (only if caching is enabled)
      if (_cacheEnabled)
      {
        _ = Task.Run(async () =>
        {
          try
          {
            var serialized = System.Text.Json.JsonSerializer.Serialize(product);
            var options = new DistributedCacheEntryOptions
            {
              AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
            await _cache.SetStringAsync(cacheKey, serialized, options);
          }
          catch (Exception ex)
          {
            Console.Error.WriteLine($"[Cache Error] Failed to write to cache: {ex.Message}");
          }
        });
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
        Price = productDto.Price,
        UpdatedAt = DateTime.UtcNow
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
      product.UpdatedAt = DateTime.UtcNow;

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
