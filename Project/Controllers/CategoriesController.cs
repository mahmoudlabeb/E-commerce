using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Common;
using Project.Application.DTOs.Category;
using Project.Application.Interfaces;
using Project.Domain.Common;
using Project.Application.DTOs.Product;

namespace Project.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public CategoriesController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequestDto request)
    {
        var result = await _categoryService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponseDto<CategoryDto>>.Success(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound(ApiResponse<CategoryDto>.NotFound($"Category with ID {id} not found."));

        return Ok(ApiResponse<CategoryDto>.Success(category));
    }

    [HttpGet("{id}/products")]
    public async Task<IActionResult> GetProductsByCategory(int id, [FromQuery] PagedRequestDto request)
    {
        // Leverage ProductService to get products by categoryId
        var result = await _productService.GetAllAsync(request, categoryId: id);
        return Ok(ApiResponse<PagedResponseDto<ProductDto>>.Success(result));
    }

    [HttpPost]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<CategoryDto>.Failure("Invalid payload.", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var result = await _categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<CategoryDto>.Created(result));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<bool>.Failure("Invalid payload.", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var success = await _categoryService.UpdateAsync(id, dto);
        if (!success)
            return NotFound(ApiResponse<bool>.NotFound($"Category with ID {id} not found."));

        return Ok(ApiResponse<bool>.Success(true, "Category updated successfully."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _categoryService.DeleteAsync(id);
            if (!success)
                return NotFound(ApiResponse<bool>.NotFound($"Category with ID {id} not found."));

            return Ok(ApiResponse<bool>.Success(true, "Category deleted successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Failure(ex.Message));
        }
    }
}
