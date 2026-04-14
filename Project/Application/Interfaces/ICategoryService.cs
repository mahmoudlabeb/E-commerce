using Project.Application.Common;
using Project.Application.DTOs.Category;

namespace Project.Application.Interfaces;

public interface ICategoryService
{
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<PagedResponseDto<CategoryDto>> GetAllAsync(PagedRequestDto requestDto);
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    Task<bool> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<bool> DeleteAsync(int id);
}
