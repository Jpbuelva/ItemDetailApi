using AutoMapper;
using ItemDetailApi.Application.DTOs;
using ItemDetailApi.Application.Interfaces;
using ItemDetailApi.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ItemDetailApi.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<ProductService> _logger;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepository,
            ISellerRepository sellerRepository,
            ICategoryRepository categoryRepository,
            ILogger<ProductService> logger,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _sellerRepository = sellerRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(string id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null) return null;

                var sellerTask = _sellerRepository.GetByIdAsync(product.SellerId);
                var categoryTask = _categoryRepository.GetByIdAsync(product.CategoryId);

                await Task.WhenAll(sellerTask, categoryTask);

                var seller = sellerTask.Result;
                var category = categoryTask.Result;

                // Mapear el producto a ProductDto
                var productDto = _mapper.Map<ProductDto>(product);

                // Asignar manualmente Seller y Category
                productDto.Seller = _mapper.Map<SellerDto>(seller);
                productDto.Category = _mapper.Map<CategoryDto>(category);

         

                return new ProductResponseDto
                {
                    Product = productDto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo producto con ID {ProductId}", id);
                throw;
            }
        }
    }
}