using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.Application.Common;
using Project.Application.DTOs.Category;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using Project.Domain.Interfaces;

namespace Project.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetQueryable()
            .Include(c => c.SubCategories)
            .FirstOrDefaultAsync(c => c.Id == id);

        return category == null ? null : _mapper.Map<CategoryDto>(category);
    }

    public async Task<PagedResponseDto<CategoryDto>> GetAllAsync(PagedRequestDto requestDto)
    {
        var query = _unitOfWork.Categories.GetQueryable();

        if (!string.IsNullOrWhiteSpace(requestDto.SearchTerm))
        {
            var search = requestDto.SearchTerm.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(search) || 
                                     (c.Description != null && c.Description.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(requestDto.SortColumn))
        {
            bool isDesc = requestDto.SortDirection?.ToLower() == "desc";
            query = requestDto.SortColumn.ToLower() switch
            {
                "name" => isDesc ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
                "createdat" => isDesc ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                _ => query.OrderByDescending(c => c.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(c => c.CreatedAt);
        }

        var count = await query.CountAsync();
        var items = await query
            .Include(c => c.SubCategories)
            .Skip((requestDto.PageNumber - 1) * requestDto.PageSize)
            .Take(requestDto.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<CategoryDto>>(items);
        return new PagedResponseDto<CategoryDto>(dtos, count, requestDto.PageNumber, requestDto.PageSize);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            ParentCategoryId = dto.ParentCategoryId
        };

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return false;

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.ImageUrl = dto.ImageUrl;
        category.ParentCategoryId = dto.ParentCategoryId;

        _unitOfWork.Categories.Update(category);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return false;

        var hasChildren = await _unitOfWork.Categories.GetQueryable().AnyAsync(c => c.ParentCategoryId == id);
        if (hasChildren) throw new InvalidOperationException("Cannot delete category with subcategories.");

        category.IsDeleted = true; // Soft delete
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.CompleteAsync();

        return true;
    }
}
