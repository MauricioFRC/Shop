using Core.DTOs.Category;
using Core.Entities;
using Core.Request;

namespace Core.Interfaces.Service;

public interface ICategoryService
{
    /// <summary>
    /// Get all categories name
    /// </summary>
    /// <returns>List of categories name</returns>
    public Task<IReadOnlyList<CategoryResponseDto>> GetCategories();

    /// <summary>
    /// Create a new category
    /// </summary>
    /// <param name="createCategoryRequest">CreateCategoryRequest</param>
    /// <returns>CategoryResponseDTO</returns>
    public Task<CategoryResponseDto> CreateCategory(CreateCategoryRequest createCategoryRequest);

    /// <summary>
    /// Update a category
    /// </summary>
    /// <param name="id">Id of the category to update</param>
    /// <param name="updateCategoryRequest">UpdateCategoryDto</param>
    /// <returns>CategoryResponseDto</returns>
    public Task<CategoryResponseDto> UpdateCategory(int id, UpdateCategoryDto updateCategoryRequest);

    /// <summary>
    /// Method to delete a category
    /// </summary>
    /// <param name="id">Id of the category to delete</param>
    /// <returns>CategoryResponseDto</returns>
    public Task<CategoryResponseDto> DeleteCategory(int id);

    /// <summary>
    /// Method to search a category by id
    /// </summary>
    /// <param name="id">Id of the category to search</param>
    /// <returns>CategoryResponseDto</returns>
    public Task<CategoryResponseDto?> SearchCategory(int id);
}
