using Core.DTOs.Category;
using Core.Entities;
using Core.Request;

namespace Core.Interfaces.Repository;

public interface ICategoryRepository
{
    public Task<IReadOnlyList<Category>> GetCategories();
    public Task<Category> CreateCategory(Category category);
    public Task<CategoryResponseDto> UpdateCategory(int id, UpdateCategoryDto updateCategoryRequest);
    public Task<CategoryResponseDto> DeleteCategory(int id);
    public Task<CategoryResponseDto> SearchCategory(int id);
    public Task<List<CategoryResponseDto>> ListCategories();
}
