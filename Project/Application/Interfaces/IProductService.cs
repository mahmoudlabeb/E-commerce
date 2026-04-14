using Project.Application.Common;
using Project.Application.DTOs.Product;

namespace Project.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto?> GetByIdAsync(int id);
    Task<PagedResponseDto<ProductDto>> GetAllAsync(PagedRequestDto requestDto, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<bool> UpdateAsync(int id, UpdateProductDto dto, string userId, bool isAdmin);
    Task<bool> DeleteAsync(int id, string userId, bool isAdmin);
}
