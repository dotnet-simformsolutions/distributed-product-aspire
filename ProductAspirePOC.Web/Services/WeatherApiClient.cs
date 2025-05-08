using ProductAspirePOC.Shared.Models;

namespace ProductAspirePOC.Web.Services;

// Service class for interacting with the Weather API
public class WeatherApiClient(HttpClient httpClient)
{
  public async Task<WeatherForecast[]> GetWeatherAsync(int maxItems = 10, CancellationToken cancellationToken = default)
  {
    List<WeatherForecast>? forecasts = null;

    await foreach (var forecast in httpClient.GetFromJsonAsAsyncEnumerable<WeatherForecast>("https://localhost:4000/api/WeatherForecast", cancellationToken))
    {
      if (forecasts?.Count >= maxItems)
      {
        break;
      }
      if (forecast is not null)
      {
        forecasts ??= [];
        forecasts.Add(forecast);
      }
    }

    return forecasts?.ToArray() ?? [];
  }
}
