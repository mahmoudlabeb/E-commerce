using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Common;
using Project.Application.DTOs.Product;
using Project.Application.Interfaces;
using Project.Domain.Common;

namespace Project.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequestDto request)
    {
        var result = await _productService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponseDto<ProductDto>>.Success(result));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name, [FromQuery] PagedRequestDto request)
    {
        request.SearchTerm = name;
        var result = await _productService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponseDto<ProductDto>>.Success(result));
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter(
        [FromQuery] int? categoryId, 
        [FromQuery] decimal? minPrice, 
        [FromQuery] decimal? maxPrice, 
        [FromQuery] PagedRequestDto request)
    {
        var result = await _productService.GetAllAsync(request, categoryId, minPrice, maxPrice);
        return Ok(ApiResponse<PagedResponseDto<ProductDto>>.Success(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
            return NotFound(ApiResponse<ProductDto>.NotFound($"Product with ID {id} not found."));

        return Ok(ApiResponse<ProductDto>.Success(product));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<ProductDto>.Failure("Invalid payload.", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        // Enforce the SellerId to be the current authenticated user to prevent spoofing
        dto.SellerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? dto.SellerId;

        var result = await _productService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ProductDto>.Created(result));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<bool>.Failure("Invalid payload.", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized(ApiResponse<bool>.Unauthorized());

        var isAdmin = User.IsInRole(RoleConstants.Admin);

        try
        {
            var success = await _productService.UpdateAsync(id, dto, userId, isAdmin);
            if (!success)
                return NotFound(ApiResponse<bool>.NotFound($"Product with ID {id} not found."));

            return Ok(ApiResponse<bool>.Success(true, "Product updated successfully."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<bool>.Forbidden(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized(ApiResponse<bool>.Unauthorized());

        var isAdmin = User.IsInRole(RoleConstants.Admin);

        try
        {
            var success = await _productService.DeleteAsync(id, userId, isAdmin);
            if (!success)
                return NotFound(ApiResponse<bool>.NotFound($"Product with ID {id} not found."));

            return Ok(ApiResponse<bool>.Success(true, "Product deleted successfully."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<bool>.Forbidden(ex.Message));
        }
    }
}
