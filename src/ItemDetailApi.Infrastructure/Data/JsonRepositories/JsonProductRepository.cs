using ItemDetailApi.Domain.Entities;
using ItemDetailApi.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ItemDetailApi.Infrastructure.Data.JsonRepositories
{
    public class JsonProductRepository : IProductRepository
    {
        private readonly string _filePath;
        private readonly List<Product> _products;

        public JsonProductRepository(string filePath)
        {
            _filePath = filePath;
            _products = LoadData();
        }

        public Task<Product?> GetByIdAsync(string id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return Task.FromResult(_products);
        }

        private List<Product> LoadData()
        {
            if (!File.Exists(_filePath))
                return new List<Product>();

            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            catch
            {
                return new List<Product>();
            }
        }
    }
}