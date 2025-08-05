using Microsoft.EntityFrameworkCore;
using ProductAspirePOC.ApiService.Data;

namespace ProductAspirePOC.Worker;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<Worker> _logger;

    public Worker(IServiceProvider serviceProvider, ILogger<Worker> logger)
    {
      _serviceProvider = serviceProvider;
      _logger = logger;
    }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    while (!stoppingToken.IsCancellationRequested)
    {
      using var scope = _serviceProvider.CreateScope();
      var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

      // Log product count
      var products = await db.Products.ToListAsync(stoppingToken);
      _logger.LogInformation("Worker running at: {time}, found {count} products", DateTimeOffset.Now, products.Count);

      // Cleanup: Remove products not updated in the last 30 days
      var cutoffDate = DateTime.UtcNow.AddDays(-30);
      var oldProducts = await db.Products
          .Where(p => p.UpdatedAt < cutoffDate)
          .ToListAsync(stoppingToken);

      if (oldProducts.Any())
      {
        db.Products.RemoveRange(oldProducts);
        await db.SaveChangesAsync(stoppingToken);
        _logger.LogInformation("Cleaned up {count} old products at {time}", oldProducts.Count, DateTimeOffset.Now);
      }
      else
      {
        _logger.LogInformation("No old products to clean up at {time}", DateTimeOffset.Now);
      }

      await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
    }
  }
}
