using api_catalog_service.DTOs;

namespace api_catalog_service.Services
{

    namespace api_catalog_service.Services
    {
        public interface IProductService
        {
            Task<ProductResponse> CreateProductAsync(CreateProductRequest request);
            Task<ProductResponse> GetProductByIdAsync(int id);
            Task<List<ProductResponse>> GetAllProductsAsync();
            Task<ProductResponse> UpdateProductAsync(int id, CreateProductRequest request);
            Task<bool> DeleteProductAsync(int id);
        }
    }

}
