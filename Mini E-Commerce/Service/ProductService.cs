using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Models;
using Mini_E_Commerce.Repository;

namespace Mini_E_Commerce.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var productsFromDB = await _productRepository.GetAllProductsAsync();
            return productsFromDB.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
            }).ToList();
        }
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var productFromDB = await _productRepository.GetProductByIdAsync(id);
            if (productFromDB is null) return null;

            return new ProductDto
            {
                Id = productFromDB.Id,
                Name = productFromDB.Name,
                Price = productFromDB.Price,
                CategoryId = productFromDB.CategoryId,
                CategoryName = productFromDB.Category.Name
            };
        }

        public async Task<IEnumerable<ProductDto>?> GetProductsByCategoryIdAsync(int categoryId)
        {
            var productFromDB = await _productRepository.GetProductByCategoryAsync(categoryId);
            if (!productFromDB.Any()) return null;

            return productFromDB.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,

            }).ToList();
        }
        public async Task<IEnumerable<ProductDto>?> GetProductByCategoryNameAsync(string categoryName)
        {
            var products = await _productRepository.GetProductByCategoryNameAsync(categoryName);
            if (products is null) return null;

            return products.Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,

            }).ToList();
        }
        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name)) throw new Exception("Product Name Is Required");

            if (dto.Price <= 0) throw new Exception("Invalid Price");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
            };

            var createdProduct = await _productRepository.CreateProdcutAsync(product);
            return new ProductDto
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name,
                Price = createdProduct.Price,
                CategoryId = createdProduct.CategoryId,
                CategoryName = createdProduct.Category.Name
            };
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var productFromDB = await _productRepository.GetProductByIdAsync(id);
            if (productFromDB is null) return null;

            productFromDB.Name = dto.Name;
            productFromDB.Price = dto.Price;
            productFromDB.CategoryId = dto.CategoryId;

            var updatedProduct = await _productRepository.UpdateProdcutAsync(productFromDB);

            return new ProductDto
            {
                Id = updatedProduct.Id,
                Name = updatedProduct.Name,
                Price = updatedProduct.Price,
                CategoryId = updatedProduct.CategoryId,
                CategoryName = updatedProduct.Category.Name,
            };
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var productFromDB = await _productRepository.GetProductByIdAsync(id);
            if (productFromDB is null) throw new Exception($"This Product With This Id: {id} Not Found .");

            await _productRepository.DeleteProdcutAsync(id);
            return true;
        }
    }
}
