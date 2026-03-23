using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Models;
using Mini_E_Commerce.Repository;

namespace Mini_E_Commerce.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDto>?> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();
            if (!categories.Any()) { return null; }

            return categories.Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name
            });
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (category is null) { return null; }

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        public async Task<CategoryDto?> GetCategoryByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new Exception("Category Name Is Required.");

            var category = await _categoryRepository.GetCategoryByNameAsync(name);
            if (category is null) return null;

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name)) throw new Exception("Category Name Is Required.");

            var categoriesFromDb = await _categoryRepository.GetAllCategoriesAsync();
            if (categoriesFromDb.Any(x => x.Name.ToLower() == dto.Name.ToLower())) throw new Exception("Category Is Already Exsit");

            var category = new Category
            {
                Name = dto.Name,
            };

            var createdCategory = await _categoryRepository.CreateCategoryAsync(category);

            return new CategoryDto
            {
                Id = createdCategory.Id,
                Name = createdCategory.Name,
            };
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var categoryFromDB = await _categoryRepository.GetCategoryByIdAsync(id);
            if (categoryFromDB is null) { return null; }

            categoryFromDB.Name = dto.Name;

            var updatedCategory = await _categoryRepository.UpdateCategoryAsync(categoryFromDB);
            return new CategoryDto
            {
                Id = updatedCategory.Id,
                Name = updatedCategory.Name,
            };
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var categoryFromDB = await _categoryRepository.GetCategoryByIdAsync(id);
            if (categoryFromDB is null) return false;

            await _categoryRepository.DeleteCategoryAsync(id);
            return true;
        }
    }
}
