using ItemDetailApi.Application.DTOs;
using ItemDetailApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ItemDetailApi.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("ID de producto vacío o nulo recibido");
                return BadRequest(new { message = "El ID del producto es requerido" });
            }

            try
            {
                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado", id);
                    return NotFound(new { message = $"Producto con ID {id} no encontrado" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo producto con ID {ProductId}", id);
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
 
    }
}