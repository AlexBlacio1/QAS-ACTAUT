using AlexisVallejoAutonomo.Models;
using Newtonsoft.Json;
using System.Runtime.Intrinsics.X86;
namespace AlexisVallejoAutonomo.Services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;
        private const string apiUrl = "https://fakestoreapi.com/products";

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<Product>> GetProductsAsync()
        {
            var response = await _httpClient.GetStringAsync(apiUrl);
            var products = JsonConvert.DeserializeObject<List<Product>>(response);
            return products ?? new List<Product>();
        }
    }
}
