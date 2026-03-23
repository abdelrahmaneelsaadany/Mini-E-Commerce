using Microsoft.EntityFrameworkCore;
using Mini_E_Commerce.Models;

namespace Mini_E_Commerce.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }
        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        public async Task<IEnumerable<Product>> GetProductByCategoryAsync(int CategoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == CategoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductByCategoryNameAsync(string categoryName)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category.Name.ToLower() == categoryName.ToLower())
                .ToListAsync();
        }
        public async Task<Product> CreateProdcutAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return await _context.Products
                .Include(p => p.Category)
                .FirstAsync(p => p.Id == product.Id);
        }

        public async Task<Product> UpdateProdcutAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return await _context.Products
              .Include(p => p.Category)
              .FirstAsync(p => p.Id == product.Id);
        }

        public async Task<bool> DeleteProdcutAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
