using System.Net.Http.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class BackendService(IHttpClientFactory factory)
{
    public async Task<List<Product>> GetProducts()
    {
        var client = factory.CreateClient("BackendService");
        return await client.GetFromJsonAsync<List<Product>>("/api/products") ?? [];
    }
}