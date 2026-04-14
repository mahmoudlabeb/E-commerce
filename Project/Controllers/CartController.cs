using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Common;
using Project.Application.DTOs.Cart;
using Project.Application.Interfaces;

namespace Project.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private string? GuestSessionId => Request.Headers["X-Guest-Session-Id"].ToString();

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _cartService.GetCartAsync(UserId, GuestSessionId);
        return Ok(ApiResponse<CartDto>.Success(result));
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddToCartDto dto)
    {
        var result = await _cartService.AddToCartAsync(UserId, GuestSessionId, dto);
        return Ok(ApiResponse<CartDto>.Success(result));
    }

    [HttpPut("items/{productId}")]
    public async Task<IActionResult> UpdateQuantity(int productId, [FromBody] UpdateCartItemDto dto)
    {
        var result = await _cartService.UpdateQuantityAsync(UserId, GuestSessionId, productId, dto.Quantity);
        return Ok(ApiResponse<CartDto>.Success(result));
    }

    [HttpDelete("items/{productId}")]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var result = await _cartService.RemoveFromCartAsync(UserId, GuestSessionId, productId);
        return Ok(ApiResponse<CartDto>.Success(result));
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var result = await _cartService.ClearCartAsync(UserId, GuestSessionId);
        return Ok(ApiResponse<CartDto>.Success(result));
    }

    [HttpPost("apply-promo")]
    public async Task<IActionResult> ApplyPromo([FromQuery] string code)
    {
        try
        {
            var result = await _cartService.ApplyPromoCodeAsync(UserId, GuestSessionId, code);
            return Ok(ApiResponse<CartDto>.Success(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CartDto>.Failure(ex.Message));
        }
    }

    [HttpGet("checkout-summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _cartService.GetCheckoutSummaryAsync(UserId, GuestSessionId);
        return Ok(ApiResponse<CheckoutSummaryDto>.Success(result));
    }
}
