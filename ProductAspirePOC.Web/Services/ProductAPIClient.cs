using ProductAspirePOC.Shared.Models;

namespace ProductAspirePOC.Web.Services
{
  // Service class for interacting with the Product API
  public class ProductAPIClient
  {
    private HttpClient _http;
    public ProductAPIClient(HttpClient httpClient)
    {
      _http = httpClient;
    }
    public async Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
      return await _http.GetFromJsonAsync<List<Product>>("api/products", cancellationToken) ?? new();
    }

    public async Task<HttpResponseMessage> AddEmployeeAsync(ProductDto productData, CancellationToken cancellationToken = default)
    {
      var response = await _http.PostAsJsonAsync("api/products", productData, cancellationToken);
      response.EnsureSuccessStatusCode();
      return response;
    }
    public async Task<HttpResponseMessage> EditProductAsync(int productId, ProductDto productData, CancellationToken cancellationToken = default)
    {
      var response = await _http.PutAsJsonAsync($"api/products/{productId}", productData, cancellationToken);
      response.EnsureSuccessStatusCode();
      return response;
    }

    public async Task<HttpResponseMessage> DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
      var response = await _http.DeleteAsync($"api/products/{productId}", cancellationToken);
      response.EnsureSuccessStatusCode();
      return response;
    }

  }
}
