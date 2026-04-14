using AutoMapper;
using Microsoft.EntityFrameworkCore;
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

    public async Task<IEnumerable<PromoCodeDto>> GetAllAsync()
    {
        var promos = await _unitOfWork.PromoCodes.GetAllAsync();
        return _mapper.Map<IEnumerable<PromoCodeDto>>(promos);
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
