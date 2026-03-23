using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Service;

namespace Mini_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var products = await _productService.GetAllProductsAsync();
            if (!products.Any()) return NoContent();
            return Ok(products);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NoContent();
            return Ok(product);
        }

        [HttpGet("categoryId/{categoryId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetProductsByCategoryId(int categoryId)
        {
            var products = await _productService.GetProductsByCategoryIdAsync(categoryId);
            if (products == null) return NoContent();
            return Ok(products);
        }

        [HttpGet("category/{categoryName}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetProductsByCategoryName(string categoryName)
        {
            var products = await _productService.GetProductByCategoryNameAsync(categoryName);
            if (products == null) return NoContent();
            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProductAsync([FromBody] CreateProductDto dto)
        {
            var product = await _productService.CreateProductAsync(dto);

            return Ok(product);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProductAsync(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _productService.UpdateProductAsync(id, dto);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var product = await _productService.DeleteProductAsync(id);
            return Ok(product);
        }
    }
}
