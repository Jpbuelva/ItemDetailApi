using AutoMapper;
using ItemDetailApi.Application.DTOs;
using ItemDetailApi.Application.Services;
using ItemDetailApi.Domain.Entities;
using ItemDetailApi.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace ItemDetailApi.Tests.Application.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<ISellerRepository> _mockSellerRepository;
        private readonly Mock<ICategoryRepository> _mockCategoryRepository;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockSellerRepository = new Mock<ISellerRepository>();
            _mockCategoryRepository = new Mock<ICategoryRepository>();
            _mockLogger = new Mock<ILogger<ProductService>>();
            _mockMapper = new Mock<IMapper>();
        
            _productService = new ProductService(
                _mockProductRepository.Object,
                _mockSellerRepository.Object,
                _mockCategoryRepository.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
        {
            // Arrange
            var productId = "MLA123456789";
            var sellerId = "SELLER123";
            var categoryId = "MLA1051";

            var product = new Product
            {
                Id = productId,
                Title = "iPhone 13",
                SellerId = sellerId,
                CategoryId = categoryId,
                Price = 899999,
                Description = "Excelente teléfono"
            };

            var seller = new Seller
            {
                Id = sellerId,
                Name = "TecnoStore Oficial",
                Reputation = 4.8m
            };

            var category = new Category
            {
                Id = categoryId,
                Name = "Celulares y Smartphones"
            };

            var productDto = new ProductDto
            {
                Id = productId,
                Title = "iPhone 13",
                Price = 899999,
                Description = "Excelente teléfono"
            };

            var sellerDto = new SellerDto
            {
                Id = sellerId,
                Name = "TecnoStore Oficial",
                Reputation = 4.8m
            };

            var categoryDto = new CategoryDto
            {
                Id = categoryId,
                Name = "Celulares y Smartphones"
            };

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(product);

            _mockSellerRepository
                .Setup(repo => repo.GetByIdAsync(sellerId))
                .ReturnsAsync(seller);

            _mockCategoryRepository
                .Setup(repo => repo.GetByIdAsync(categoryId))
                .ReturnsAsync(category);

            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _mockMapper.Setup(m => m.Map<SellerDto>(seller)).Returns(sellerDto);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Product);
            Assert.Equal(productId, result.Product.Id);
            Assert.Equal("iPhone 13", result.Product.Title);
            Assert.Equal(899999, result.Product.Price);
            Assert.Equal("TecnoStore Oficial", result.Product.Seller.Name);
            Assert.Equal("Celulares y Smartphones", result.Product.Category.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithNonExistentId_ReturnsNull()
        {
            // Arrange
            var nonExistentId = "MLA999999999";

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(nonExistentId))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetProductByIdAsync(nonExistentId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithNullSeller_ReturnsProductWithEmptySeller()
        {
            // Arrange
            var productId = "MLA123456789";
            var categoryId = "MLA1051";

            var product = new Product
            {
                Id = productId,
                Title = "iPhone 13",
                SellerId = "NON_EXISTENT_SELLER",
                CategoryId = categoryId
            };

            var category = new Category
            {
                Id = categoryId,
                Name = "Celulares y Smartphones"
            };

            var productDto = new ProductDto { Id = productId, Title = "iPhone 13" };
            var categoryDto = new CategoryDto { Id = categoryId, Name = "Celulares y Smartphones" };
            var emptySellerDto = new SellerDto { Id = string.Empty, Name = string.Empty };

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(product);

            _mockSellerRepository
                .Setup(repo => repo.GetByIdAsync("NON_EXISTENT_SELLER"))
                .ReturnsAsync((Seller?)null);

            _mockCategoryRepository
                .Setup(repo => repo.GetByIdAsync(categoryId))
                .ReturnsAsync(category);

            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);
            // Simulate mapping null Seller to empty SellerDto
            _mockMapper.Setup(m => m.Map<SellerDto>(It.IsAny<Seller>())).Returns(emptySellerDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Product.Seller);
            Assert.Equal(string.Empty, result.Product.Seller.Id);
            Assert.Equal(string.Empty, result.Product.Seller.Name);
            Assert.NotNull(result.Product.Category);
            Assert.Equal("Celulares y Smartphones", result.Product.Category.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithNullCategory_ReturnsProductWithEmptyCategory()
        {
            // Arrange
            var productId = "MLA123456789";
            var sellerId = "SELLER123";

            var product = new Product
            {
                Id = productId,
                Title = "iPhone 13",
                SellerId = sellerId,
                CategoryId = "NON_EXISTENT_CATEGORY"
            };

            var seller = new Seller
            {
                Id = sellerId,
                Name = "TecnoStore Oficial"
            };

            var productDto = new ProductDto { Id = productId, Title = "iPhone 13" };
            var sellerDto = new SellerDto { Id = sellerId, Name = "TecnoStore Oficial" };
            var emptyCategoryDto = new CategoryDto { Id = string.Empty, Name = string.Empty };

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(product);

            _mockSellerRepository
                .Setup(repo => repo.GetByIdAsync(sellerId))
                .ReturnsAsync(seller);

            _mockCategoryRepository
                .Setup(repo => repo.GetByIdAsync("NON_EXISTENT_CATEGORY"))
                .ReturnsAsync((Category?)null);

            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _mockMapper.Setup(m => m.Map<SellerDto>(seller)).Returns(sellerDto);
            // Simulate mapping null Category to empty CategoryDto
            _mockMapper.Setup(m => m.Map<CategoryDto>(It.IsAny<Category>())).Returns(emptyCategoryDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Product.Category);
            Assert.Equal(string.Empty, result.Product.Category.Id);
            Assert.Equal(string.Empty, result.Product.Category.Name);
            Assert.NotNull(result.Product.Seller);
            Assert.Equal("TecnoStore Oficial", result.Product.Seller.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenRepositoryThrowsException_ThrowsException()
        {
            // Arrange
            var productId = "MLA123456789";
            var exceptionMessage = "Error de base de datos";

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _productService.GetProductByIdAsync(productId));

            Assert.Equal(exceptionMessage, exception.Message);
        }

        [Fact]
        public async Task GetProductByIdAsync_LogsError_WhenExceptionOccurs()
        {
            // Arrange
            var productId = "MLA123456789";
            var exception = new Exception("Test exception");

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ThrowsAsync(exception);

            // Act
            await Assert.ThrowsAsync<Exception>(() =>
                _productService.GetProductByIdAsync(productId));

            // Assert - Verificar que se llamó al logger
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error obteniendo producto")),
                    exception,
                    It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)),
                Times.Once);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithEmptyProductId_ReturnsNull()
        {
            // Arrange
            var emptyId = "";

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(emptyId))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetProductByIdAsync(emptyId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithProductHavingNullProperties_ReturnsMappedProduct()
        {
            // Arrange
            var productId = "MLA123456789";
            var sellerId = "SELLER123";
            var categoryId = "MLA1051";

            var product = new Product
            {
                Id = productId,
                Title = null, // Propiedad null
                SellerId = sellerId,
                CategoryId = categoryId,
                Price = 0,
                Description = null,
                Images = null,
                Details = new ProductDetails
                {
                    Brand = null,
                    Model = null,
                    Warranty = null,
                    Specifications = null
                }
            };

            var seller = new Seller
            {
                Id = sellerId,
                Name = "TecnoStore Oficial",
                Location = new SellerLocation
                {
                    City = null,
                    State = null,
                    Country = null
                }
            };

            var category = new Category
            {
                Id = categoryId,
                Name = "Celulares",
                Path = null
            };

            var productDto = new ProductDto { Id = productId, Title = null, Description = null, Images = null, Details = new ProductDetailsDto { Brand = null } };
            var sellerDto = new SellerDto { Id = sellerId, Name = "TecnoStore Oficial" };
            var categoryDto = new CategoryDto { Id = categoryId, Name = "Celulares" };

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(product);

            _mockSellerRepository
                .Setup(repo => repo.GetByIdAsync(sellerId))
                .ReturnsAsync(seller);

            _mockCategoryRepository
                .Setup(repo => repo.GetByIdAsync(categoryId))
                .ReturnsAsync(category);

            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _mockMapper.Setup(m => m.Map<SellerDto>(seller)).Returns(sellerDto);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Product.Title);
            Assert.Null(result.Product.Description);
            Assert.Null(result.Product.Images);
            Assert.Null(result.Product.Details.Brand);
            Assert.NotNull(result.Product.Seller);
            Assert.NotNull(result.Product.Category);
        }

        [Theory]
        [InlineData("MLA123456789")]
        [InlineData("MLA987654321")]
        [InlineData("MLA111222333")]
        public async Task GetProductByIdAsync_WithDifferentValidIds_CallsRepositoryWithCorrectId(string productId)
        {
            // Arrange
            var product = new Product { Id = productId, SellerId = "SELLER123", CategoryId = "CAT123" };
            var seller = new Seller { Id = "SELLER123", Name = "Test Seller" };
            var category = new Category { Id = "CAT123", Name = "Test Category" };

            var productDto = new ProductDto { Id = productId };
            var sellerDto = new SellerDto { Id = "SELLER123", Name = "Test Seller" };
            var categoryDto = new CategoryDto { Id = "CAT123", Name = "Test Category" };

            _mockProductRepository
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(product);

            _mockSellerRepository
                .Setup(repo => repo.GetByIdAsync("SELLER123"))
                .ReturnsAsync(seller);

            _mockCategoryRepository
                .Setup(repo => repo.GetByIdAsync("CAT123"))
                .ReturnsAsync(category);

            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _mockMapper.Setup(m => m.Map<SellerDto>(seller)).Returns(sellerDto);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(productId, result.Product.Id);

            // Verify repository calls
            _mockProductRepository.Verify(repo => repo.GetByIdAsync(productId), Times.Once);
            _mockSellerRepository.Verify(repo => repo.GetByIdAsync("SELLER123"), Times.Once);
            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync("CAT123"), Times.Once);
        }
    }
}