using Project.Application.DTOs.Cart;

namespace Project.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string? userId, string? guestSessionId);
    Task<CartDto> AddToCartAsync(string? userId, string? guestSessionId, AddToCartDto dto);
    Task<CartDto> UpdateQuantityAsync(string? userId, string? guestSessionId, int productId, int quantity);
    Task<CartDto> RemoveFromCartAsync(string? userId, string? guestSessionId, int productId);
    Task<CartDto> ClearCartAsync(string? userId, string? guestSessionId);
    Task<CartDto> ApplyPromoCodeAsync(string? userId, string? guestSessionId, string promoCode);
    Task<CheckoutSummaryDto> GetCheckoutSummaryAsync(string? userId, string? guestSessionId);
    Task MergeCartAsync(string userId, string guestSessionId);
}
