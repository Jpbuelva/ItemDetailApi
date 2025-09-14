using ItemDetailApi.Domain.Entities;

namespace ItemDetailApi.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(string id);
    }
}