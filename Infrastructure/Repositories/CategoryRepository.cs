using Core.DTOs.Category;
using Core.Entities;
using Core.Interfaces.Repository;
using Core.Request;
using Infrastructure.Context;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(AplicationDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetCategories()
    {
        return await context.Categories.AsNoTracking().ToListAsync();
    }

    public async Task<Category> CreateCategory(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<CategoryResponseDto> UpdateCategory(int id, UpdateCategoryDto updateCategoryRequest)
    {
        var updatedCategory = await context.Categories.FirstOrDefaultAsync(c => c.Id == id);

        updateCategoryRequest.Adapt(updatedCategory);

        context.Categories.Update(updatedCategory);
        await context.SaveChangesAsync();

        return updatedCategory.Adapt<CategoryResponseDto>();
    }

    public async Task<CategoryResponseDto> DeleteCategory(int id)
    {
        var deletedCategory = await context.Categories.FirstOrDefaultAsync(c => c.Id == id);

        context.Categories.Remove(deletedCategory);
        await context.SaveChangesAsync();

        return deletedCategory.Adapt<CategoryResponseDto>();
    }

    public async Task<CategoryResponseDto> SearchCategory(int id)
    {
        var searchCategory = await context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        return searchCategory.Adapt<CategoryResponseDto>();
    }

    public async Task<List<CategoryResponseDto>> ListCategories()
    {
        var categoryList = await context.Categories.ToListAsync();
        return categoryList.Adapt<List<CategoryResponseDto>>();
    }
}
