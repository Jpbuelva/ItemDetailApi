using ItemDetailApi.Domain.Entities;

namespace ItemDetailApi.Domain.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(string id);
        Task<List<Product>> GetAllAsync();
    }
}