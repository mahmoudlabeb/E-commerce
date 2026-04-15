using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Common;
using Project.Application.DTOs.PromoCode;
using Project.Application.Interfaces;

namespace Project.Controllers.Admin;

[Route("api/admin/[controller]")]
[ApiController]
[Authorize(Roles = RoleConstants.Admin)]
public class PromoCodesController : ControllerBase
{
    private readonly IPromoCodeService _promoCodeService;

    public PromoCodesController(IPromoCodeService promoCodeService)
    {
        _promoCodeService = promoCodeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequestDto request)
    {
        var result = await _promoCodeService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponseDto<PromoCodeDto>>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePromoCodeDto dto)
    {
        var result = await _promoCodeService.CreateAsync(dto);
        return Ok(ApiResponse<PromoCodeDto>.Success(result));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePromoCodeDto dto)
    {
        var success = await _promoCodeService.UpdateAsync(id, dto);
        if (!success) return NotFound(ApiResponse<bool>.NotFound());
        
        return Ok(ApiResponse<bool>.Success(true, "Promo code updated successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _promoCodeService.DeleteAsync(id);
        if (!success) return NotFound(ApiResponse<bool>.NotFound());
        
        return Ok(ApiResponse<bool>.Success(true, "Promo code deleted successfully."));
    }
}
