using api_catalog_service.DTOs;
using api_catalog_service.Models;
using api_catalog_service.Repositories;
using api_catalog_service.Services.api_catalog_service.Services;

namespace api_catalog_service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository repository, ILogger<ProductService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            try
            {
                var product = new Product
                {
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    Category = request.Category,
                    Sku = request.Sku,
                    Stock = request.Stock,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow,
                     ImageUrl = request.ImageUrl
                };

                var createdProduct = await _repository.CreateAsync(product);
                _logger.LogInformation($"✅ Product created in service: {createdProduct.Name}");
                return MapToResponse(createdProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error creating product: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductResponse> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _repository.GetByIdAsync(id);
                return MapToResponse(product);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting product: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProductResponse>> GetAllProductsAsync()
        {
            try
            {
                var products = await _repository.GetAllAsync();
                return products.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting all products: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductResponse> UpdateProductAsync(int id, CreateProductRequest request)
        {
            try
            {
                var product = await _repository.GetByIdAsync(id);

                product.Name = request.Name;
                product.Description = request.Description;
                product.Price = request.Price;
                product.Category = request.Category;
                product.Sku = request.Sku;
                product.Stock = request.Stock;
                product.UpdatedAt = DateTime.UtcNow;
                product.ImageUrl = request.ImageUrl;

                var updatedProduct = await _repository.UpdateAsync(product);
                _logger.LogInformation($"✅ Product updated in service: {updatedProduct.Name}");
                return MapToResponse(updatedProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating product: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (result)
                {
                    _logger.LogInformation($"✅ Product deleted in service: ID {id}");
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error deleting product: {ex.Message}");
                throw;
            }
        }

        private ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                Sku = product.Sku,
                Stock = product.Stock,
                Status = product.Status,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                ImageUrl = product.ImageUrl
            };
        }
    }
}