using ItemDetailApi.Domain.Entities;

namespace ItemDetailApi.Domain.Interfaces.Repositories
{
    public interface ISellerRepository
    {
        Task<Seller?> GetByIdAsync(string id);
    }
}