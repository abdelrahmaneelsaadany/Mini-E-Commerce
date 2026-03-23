using Mini_E_Commerce.DTO;

namespace Mini_E_Commerce.Service
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);

        Task<IEnumerable<ProductDto>?> GetProductsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<ProductDto>?> GetProductByCategoryNameAsync(string categoryName);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);

        Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto dto);

        Task<bool> DeleteProductAsync(int id);
    }
}
