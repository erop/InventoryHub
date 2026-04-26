using System.Net.Http.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class BackendService(HttpClient client)
{
    public async Task<List<Product>> GetProducts()
    {
        var products = await client.GetFromJsonAsync<List<Product>>("http://localhost:5023/api/products");
        return products ?? [];
    }
}