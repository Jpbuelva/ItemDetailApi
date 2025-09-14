using ItemDetailApi.Domain.Entities;
using ItemDetailApi.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ItemDetailApi.Infrastructure.Data.JsonRepositories
{
    public class JsonSellerRepository : ISellerRepository
    {
        private readonly string _filePath;
        private readonly List<Seller> _sellers;

        public JsonSellerRepository(string filePath)
        {
            _filePath = filePath;
            _sellers = LoadData();
        }

        public Task<Seller?> GetByIdAsync(string id)
        {
            var seller = _sellers.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(seller);
        }

        private List<Seller> LoadData()
        {
            if (!File.Exists(_filePath))
                return new List<Seller>();

            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Seller>>(json) ?? new List<Seller>();
            }
            catch
            {
                return new List<Seller>();
            }
        }
    }
}