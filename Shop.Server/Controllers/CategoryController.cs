using Core.DTOs.Category;
using Core.Interfaces.Service;
using Core.Models;
using Core.Request;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Server.Controllers;

public class CategoryController(
    ICategoryService categoryService,
    ILogger<CategoryController> logger,
    IValidator<CreateCategoryRequest> createCategoryValidator,
    IValidator<UpdateCategoryDto> updateCategoryValidator
        ) : BaseApiController
{
    [HttpPost("category")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest createCategoryRequest)
    {
        var result = await createCategoryValidator.ValidateAsync(createCategoryRequest);
        if (!result.IsValid) return BadRequest(result.Errors);

        return Ok(await categoryService.CreateCategory(createCategoryRequest));
    }

    [HttpPut("category/{id}")]
    public async Task<IActionResult> UpdateCategory([FromRoute] int id, [FromBody] UpdateCategoryDto updateCategoryDTO)
    {
        var result = await updateCategoryValidator.ValidateAsync(updateCategoryDTO);
        if (!result.IsValid) return BadRequest(result.Errors);

        return Ok(await categoryService.UpdateCategory(id, updateCategoryDTO));
    }

    [HttpDelete("category/{id}")]
    public async Task<IActionResult> DeleteCategory([FromRoute] int id)
    {
        return Ok(await categoryService.DeleteCategory(id));
    }

    [HttpGet("category/{id}")]
    public async Task<IActionResult> SearchCategory([FromRoute] int id)
    {
        var response = await categoryService.SearchCategory(id);
        if (response == null) return NotFound();
        return Ok(response);
    }

    [Authorize]
    [HttpGet("categories")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(List<CategoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Categories()
    {
        logger.LogInformation("Start listing categories");
        var response = await categoryService.GetCategories();
        if (response.Count == 0) return NoContent();
        logger.LogInformation("List categories successful {@Categories}", response);
        return Ok(response);
    }
}
