using api_catalog_service.Data;
using api_catalog_service.Models;
using Microsoft.EntityFrameworkCore;

namespace api_catalog_service.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(CatalogDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning($"⚠️ Product not found: {id}");
                    throw new KeyNotFoundException($"Product with ID {id} not found");
                }
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Product>> GetAllAsync()
        {
            try
            {
                return await _context.Products.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Product> CreateAsync(Product product)
        {
            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"✅ Product created in repository: {product.Name}");
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in CreateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            try
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"✅ Product updated in repository: {product.Name}");
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning($"⚠️ Product not found for deletion: {id}");
                    return false;
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"✅ Product deleted from repository: {product.Name}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error in SaveChangesAsync: {ex.Message}");
                throw;
            }
        }
    }
}