using Microsoft.AspNetCore.Mvc;
using ProductAspirePOC.Shared.Models;

namespace ProductAspirePOC.ApiService.Controller
{
  // Controller responsible for handling weather forecast data (used typically as a sample/demo endpoint).
  [Route("api/[controller]")]
  [ApiController]
  public class WeatherForecastController : ControllerBase
  {
    // Static summaries to randomly assign a weather description.
    private static readonly string[] Summaries = new[]
           {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

    private readonly ILogger<WeatherForecastController> _logger;

    // Constructor that injects a logger instance (for diagnostics/logging purposes).
    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
      _logger = logger;
    }

    [HttpGet]
    public IEnumerable<WeatherForecast> Get()
    {
      return Enumerable.Range(1, 5).Select(index => new WeatherForecast
      {
        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        TemperatureC = Random.Shared.Next(-20, 55),
        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
      })
      .ToArray();
    }
  }
}
