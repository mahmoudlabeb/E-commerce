using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.Application.Common;
using Project.Application.DTOs.PromoCode;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using Project.Domain.Interfaces;

namespace Project.Application.Services;

public class PromoCodeService : IPromoCodeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PromoCodeService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PromoCodeDto?> GetByCodeAsync(string code)
    {
        var promo = await _unitOfWork.PromoCodes.GetQueryable()
            .FirstOrDefaultAsync(p => p.Code == code.ToUpper());
        
        return promo == null ? null : _mapper.Map<PromoCodeDto>(promo);
    }

    public async Task<PagedResponseDto<PromoCodeDto>> GetAllAsync(PagedRequestDto request)
    {
        var query = _unitOfWork.PromoCodes.GetQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToUpper();
            query = query.Where(p => p.Code.Contains(search));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(request.SortColumn))
        {
            bool isDesc = request.SortDirection?.ToLower() == "desc";
            query = request.SortColumn.ToLower() switch
            {
                "code" => isDesc ? query.OrderByDescending(p => p.Code) : query.OrderBy(p => p.Code),
                "discount" => isDesc ? query.OrderByDescending(p => p.DiscountPercentage) : query.OrderBy(p => p.DiscountPercentage),
                "expiry" => isDesc ? query.OrderByDescending(p => p.ExpiryDate) : query.OrderBy(p => p.ExpiryDate),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var count = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<PromoCodeDto>>(items);
        return new PagedResponseDto<PromoCodeDto>(dtos, count, request.PageNumber, request.PageSize);
    }

    public async Task<PromoCodeDto> CreateAsync(CreatePromoCodeDto dto)
    {
        var promo = new PromoCode
        {
            Code = dto.Code.ToUpper(),
            DiscountPercentage = dto.DiscountPercentage,
            ExpiryDate = dto.ExpiryDate,
            MaxUsage = dto.MaxUsage,
            CurrentUsage = 0,
            IsActive = true
        };

        await _unitOfWork.PromoCodes.AddAsync(promo);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<PromoCodeDto>(promo);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePromoCodeDto dto)
    {
        var promo = await _unitOfWork.PromoCodes.GetByIdAsync(id);
        if (promo == null) return false;

        promo.Code = dto.Code.ToUpper();
        promo.DiscountPercentage = dto.DiscountPercentage;
        promo.ExpiryDate = dto.ExpiryDate;
        promo.MaxUsage = dto.MaxUsage;
        promo.IsActive = dto.IsActive;

        _unitOfWork.PromoCodes.Update(promo);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var promo = await _unitOfWork.PromoCodes.GetByIdAsync(id);
        if (promo == null) return false;

        promo.IsDeleted = true; // Soft delete
        _unitOfWork.PromoCodes.Update(promo);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> ValidatePromoCodeAsync(string code)
    {
        var promo = await _unitOfWork.PromoCodes.GetQueryable()
            .FirstOrDefaultAsync(p => p.Code == code.ToUpper());

        if (promo == null) return false;

        return promo.IsValid;
    }
}
