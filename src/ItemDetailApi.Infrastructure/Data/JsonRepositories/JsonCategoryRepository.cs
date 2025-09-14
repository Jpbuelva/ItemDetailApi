using ItemDetailApi.Domain.Entities;
using ItemDetailApi.Domain.Interfaces.Repositories;
using System.Text.Json;

namespace ItemDetailApi.Infrastructure.Data.JsonRepositories
{
    public class JsonCategoryRepository : ICategoryRepository
    {
        private readonly string _filePath;
        private readonly List<Category> _categories;

        public JsonCategoryRepository(string filePath)
        {
            _filePath = filePath;
            _categories = LoadData();
        }

        public Task<Category?> GetByIdAsync(string id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(category);
        }

        private List<Category> LoadData()
        {
            if (!File.Exists(_filePath))
                return new List<Category>();

            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
            }
            catch
            {
                return new List<Category>();
            }
        }
    }
}