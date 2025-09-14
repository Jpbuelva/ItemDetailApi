using ItemDetailApi.Application.DTOs;

namespace ItemDetailApi.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto?> GetProductByIdAsync(string id); 
    }
}