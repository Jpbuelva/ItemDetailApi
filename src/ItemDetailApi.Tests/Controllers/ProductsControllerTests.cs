using ItemDetailApi.Application.DTOs;
using ItemDetailApi.Application.Interfaces;
using ItemDetailApi.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ItemDetailApi.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockProductService = new Mock<IProductService>();
            _mockLogger = new Mock<ILogger<ProductsController>>();
            _controller = new ProductsController(_mockProductService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetProduct_WithValidId_ReturnsOkResultWithProduct()
        {
            // Arrange
            var productId = "MLA123456789";
            var expectedProduct = new ProductResponseDto
            {
                Product = new ProductDto
                {
                    Id = productId,
                    Title = "iPhone 13",
                    Price = 899999,
                    Description = "Excelente teléfono"
                }
            };

            _mockProductService
                .Setup(service => service.GetProductByIdAsync(productId))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<ProductResponseDto>(okResult.Value);
            Assert.Equal(productId, returnValue.Product.Id);
            Assert.Equal("iPhone 13", returnValue.Product.Title);
        }


        [Theory]
        [InlineData("MLA123456789")]
        [InlineData("MLA987654321")]
        [InlineData("MLA111222333")]
        public async Task GetProduct_WithDifferentValidIds_ReturnsCorrectProduct(string productId)
        {
            // Arrange
            var expectedProduct = new ProductResponseDto
            {
                Product = new ProductDto
                {
                    Id = productId,
                    Title = $"Producto {productId}",
                    Price = 100000
                }
            };

            _mockProductService
                .Setup(service => service.GetProductByIdAsync(productId))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<ProductResponseDto>(okResult.Value);
            Assert.Equal(productId, returnValue.Product.Id);
        }

        [Fact]
        public async Task GetProduct_VerifiesServiceIsCalledOnce()
        {
            // Arrange
            var productId = "MLA123456789";
            var expectedProduct = new ProductResponseDto
            {
                Product = new ProductDto { Id = productId }
            };

            _mockProductService
                .Setup(service => service.GetProductByIdAsync(productId))
                .ReturnsAsync(expectedProduct);

            // Act
            await _controller.GetProduct(productId);

            // Assert
            _mockProductService.Verify(
                service => service.GetProductByIdAsync(productId),
                Times.Once);
        }

        [Fact]
        public async Task GetProduct_WithProductHavingNullProperties_ReturnsOk()
        {
            // Arrange
            var productId = "MLA123456789";
            var productWithNulls = new ProductResponseDto
            {
                Product = new ProductDto
                {
                    Id = productId,
                    Title = null, // Propiedad null
                    Price = 0,
                    Description = null
                }
            };

            _mockProductService
                .Setup(service => service.GetProductByIdAsync(productId))
                .ReturnsAsync(productWithNulls);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<ProductResponseDto>(okResult.Value);
            Assert.Equal(productId, returnValue.Product.Id);
            Assert.Null(returnValue.Product.Title);
        }

        [Fact]
        public async Task GetProduct_LogsError_WhenExceptionOccurs()
        {
            // Arrange
            var productId = "MLA123456789";
            var exception = new Exception("Test exception");

            _mockProductService
                .Setup(service => service.GetProductByIdAsync(productId))
                .ThrowsAsync(exception);

            // Act
            await _controller.GetProduct(productId);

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
    }
}