using Project.Application.Common;
using Project.Application.DTOs.PromoCode;

namespace Project.Application.Interfaces;

public interface IPromoCodeService
{
    Task<PromoCodeDto?> GetByCodeAsync(string code);
    Task<PagedResponseDto<PromoCodeDto>> GetAllAsync(PagedRequestDto request);
    Task<PromoCodeDto> CreateAsync(CreatePromoCodeDto dto);
    Task<bool> UpdateAsync(int id, UpdatePromoCodeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ValidatePromoCodeAsync(string code);
}
