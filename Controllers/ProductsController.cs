using api_catalog_service.DTOs;
using api_catalog_service.Services;
using api_catalog_service.Services.api_catalog_service.Services;
using Microsoft.AspNetCore.Mvc;
using NAGP.Authentication;

namespace api_catalog_service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;
        private readonly UserContext _userContext;
        public ProductController(IProductService productService, ILogger<ProductController> logger)//, UserContext userContext)
        {
            _productService = productService;
            _logger = logger;
           // _userContext = userContext;
        }

        //[RequireRole("Admin", "SuperAdmin")] // Admin OR SuperAdmin
        [HttpPost]
        public async Task<ActionResult<ProductResponse>> CreateProduct([FromBody] CreateProductRequest request)
        {
            try
            {
                var product = await _productService.CreateProductAsync(request);
                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in CreateProduct: {ex.Message}");
                return StatusCode(500, new { message = "Error creating product", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                return Ok(product);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in GetProduct: {ex.Message}");
                return StatusCode(500, new { message = "Error getting product", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductResponse>>> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in GetAllProducts: {ex.Message}");
                return StatusCode(500, new { message = "Error getting products", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponse>> UpdateProduct(int id, [FromBody] CreateProductRequest request)
        {
            try
            {
                var product = await _productService.UpdateProductAsync(id, request);
                return Ok(product);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in UpdateProduct: {ex.Message}");
                return StatusCode(500, new { message = "Error updating product", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in DeleteProduct: {ex.Message}");
                return StatusCode(500, new { message = "Error deleting product", error = ex.Message });
            }
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { status = "Healthy" });
        }
    }
}