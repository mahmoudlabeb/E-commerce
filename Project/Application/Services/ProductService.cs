using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Project.Application.Common;
using Project.Application.DTOs.Product;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using Project.Domain.Interfaces;

namespace Project.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetQueryable()
            .Include(p => p.Category)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        return product == null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<PagedResponseDto<ProductDto>> GetAllAsync(PagedRequestDto requestDto, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null)
    {
        var query = _unitOfWork.Products.GetQueryable()
            .Include(p => p.Category)
            .Include(p => p.Images)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (!string.IsNullOrWhiteSpace(requestDto.SearchTerm))
        {
            var search = requestDto.SearchTerm.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(search) || 
                                     (p.Description != null && p.Description.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(requestDto.SortColumn))
        {
            bool isDesc = requestDto.SortDirection?.ToLower() == "desc";
            query = requestDto.SortColumn.ToLower() switch
            {
                "name" => isDesc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "price" => isDesc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "createdat" => isDesc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var count = await query.CountAsync();
        var items = await query
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .Skip((requestDto.PageNumber - 1) * requestDto.PageSize)
            .Take(requestDto.PageSize)
            .ToListAsync();

        return new PagedResponseDto<ProductDto>(items, count, requestDto.PageNumber, requestDto.PageSize);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            SellerId = dto.SellerId,
            IsActive = dto.IsActive
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.CompleteAsync();
        
        // Re-fetch to get navigation properties for mapping (Category name etc)
        return await GetByIdAsync(product.Id) ?? _mapper.Map<ProductDto>(product);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto, string userId, bool isAdmin)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        // Authorization check: User must be seller or Admin
        if (product.SellerId != userId && !isAdmin)
            throw new UnauthorizedAccessException("You are not authorized to update this product.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId, bool isAdmin)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        // Authorization check: User must be seller or Admin
        if (product.SellerId != userId && !isAdmin)
            throw new UnauthorizedAccessException("You are not authorized to delete this product.");

        product.IsDeleted = true; // Soft delete
        _unitOfWork.Products.Update(product);
        await _unitOfWork.CompleteAsync();

        return true;
    }
}
