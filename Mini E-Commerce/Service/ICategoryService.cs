using Mini_E_Commerce.DTO;

namespace Mini_E_Commerce.Service
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>?> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto?> GetCategoryByNameAsync(string name);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);

        Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto dto);

        Task<bool> DeleteCategoryAsync(int id);
    }

}
