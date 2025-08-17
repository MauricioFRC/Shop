using Core.DTOs.Category;
using Core.Entities;
using Core.Interfaces.Repository;
using Core.Interfaces.Service;
using Core.Request;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponseDto>> GetCategories()
    {
        logger.LogInformation("Getting categories");
        var categories = await categoryRepository.GetCategories();

        if (categories.Count != 0) return [];
        logger.LogInformation("Get categories name successful {@Categories}", categories);

        return categories.Adapt<List<CategoryResponseDto>>();
    }

    public async Task<CategoryResponseDto> CreateCategory(CreateCategoryRequest createCategoryRequest)
    {
        logger.LogInformation("Start creating a new category {@Category}", createCategoryRequest);
        var createCategory = createCategoryRequest.Adapt<Category>();

        await categoryRepository.CreateCategory(createCategory);

        return createCategory == null
            ? throw new Exception("Cant create category")
            : createCategory.Adapt<CategoryResponseDto>();
    }

    public async Task<CategoryResponseDto> UpdateCategory(int id, UpdateCategoryDto updateCategoryDTO)
    {
        var updatedCategory = await categoryRepository.UpdateCategory(id, updateCategoryDTO);
        return updatedCategory ?? throw new Exception("No se encontró el id");
    }

    public async Task<CategoryResponseDto> DeleteCategory(int id)
    {
        ValidateId(id);
        var deletedCategory = await categoryRepository.DeleteCategory(id);
        return deletedCategory ?? throw new Exception($"No se encontró la categoria con el id {id}.");
    }

    public async Task<CategoryResponseDto?> SearchCategory(int id)
    {
        ValidateId(id);
        logger.LogInformation("Start searching category by id {Id}", id);
        var category = await categoryRepository.SearchCategory(id);
        if (category == null) return null;
        logger.LogInformation("Search category by id {Id} successful {@Category}", id, category);
        return category;
    }

    private static void ValidateId(int id)
    {
        if (id <= 0) throw new Exception("El id no puede ser negativo");
    }
}
