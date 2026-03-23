using Mini_E_Commerce.Models;

namespace Mini_E_Commerce.Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int productId);

        Task<IEnumerable<Product>> GetProductByCategoryAsync(int CategoryId);
        Task<IEnumerable<Product>> GetProductByCategoryNameAsync(string categoryName);
        Task<Product> CreateProdcutAsync(Product product);

        Task<Product> UpdateProdcutAsync(Product product);

        Task<bool> DeleteProdcutAsync(int id);

    }
}
