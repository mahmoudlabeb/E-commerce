using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.Application.DTOs.Cart;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using Project.Domain.Interfaces;

namespace Project.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CartDto> GetCartAsync(string? userId, string? guestSessionId)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        
        var cartDto = _mapper.Map<CartDto>(cart);
        
        if (cart.AppliedPromoCode != null)
        {
            cartDto.DiscountAmount = (cartDto.SubTotal * cart.AppliedPromoCode.DiscountPercentage) / 100;
        }

        return cartDto;
    }

    public async Task<CartDto> AddToCartAsync(string? userId, string? guestSessionId, AddToCartDto dto)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        
        if (product == null) throw new KeyNotFoundException("Product not found.");

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            _unitOfWork.CartItems.Update(existingItem);
        }
        else
        {
            var newItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price
            };
            await _unitOfWork.CartItems.AddAsync(newItem);
            cart.Items.Add(newItem);
        }

        await _unitOfWork.CompleteAsync();
        return await GetCartAsync(userId, guestSessionId);
    }

    public async Task<CartDto> UpdateQuantityAsync(string? userId, string? guestSessionId, int productId, int quantity)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        
        if (item == null) throw new KeyNotFoundException("Item not found in cart.");

        if (quantity <= 0)
        {
            return await RemoveFromCartAsync(userId, guestSessionId, productId);
        }

        item.Quantity = quantity;
        _unitOfWork.CartItems.Update(item);
        await _unitOfWork.CompleteAsync();

        return await GetCartAsync(userId, guestSessionId);
    }

    public async Task<CartDto> RemoveFromCartAsync(string? userId, string? guestSessionId, int productId)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        
        if (item != null)
        {
            _unitOfWork.CartItems.Delete(item);
            await _unitOfWork.CompleteAsync();
        }

        return await GetCartAsync(userId, guestSessionId);
    }

    public async Task<CartDto> ClearCartAsync(string? userId, string? guestSessionId)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        foreach (var item in cart.Items.ToList())
        {
            _unitOfWork.CartItems.Delete(item);
        }
        
        cart.AppliedPromoCodeId = null;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.CompleteAsync();

        return await GetCartAsync(userId, guestSessionId);
    }

    public async Task<CartDto> ApplyPromoCodeAsync(string? userId, string? guestSessionId, string promoCode)
    {
        var cart = await GetOrCreateCartAsync(userId, guestSessionId);
        var promo = await _unitOfWork.PromoCodes.GetQueryable()
            .FirstOrDefaultAsync(p => p.Code == promoCode.ToUpper());

        if (promo == null || !promo.IsValid)
            throw new InvalidOperationException("Invalid or expired promo code.");

        cart.AppliedPromoCodeId = promo.Id;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.CompleteAsync();

        return await GetCartAsync(userId, guestSessionId);
    }

    public async Task<CheckoutSummaryDto> GetCheckoutSummaryAsync(string? userId, string? guestSessionId)
    {
        var cart = await GetCartAsync(userId, guestSessionId);
        
        var subTotal = cart.SubTotal;
        var discount = cart.DiscountAmount;
        var shipping = subTotal > 1000 ? 0 : 50; // Example shipping logic
        var tax = (subTotal - discount) * 0.14m; // 14% VAT

        return new CheckoutSummaryDto
        {
            SubTotal = subTotal,
            DiscountAmount = discount,
            TaxAmount = tax,
            ShippingAmount = shipping,
            Total = subTotal - discount + tax + shipping
        };
    }

    public async Task MergeCartAsync(string userId, string guestSessionId)
    {
        var guestCart = await _unitOfWork.Carts.GetQueryable()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestSessionId == guestSessionId);

        if (guestCart == null || !guestCart.Items.Any()) return;

        var userCart = await _unitOfWork.Carts.GetQueryable()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (userCart == null)
        {
            guestCart.UserId = userId;
            guestCart.GuestSessionId = null;
            _unitOfWork.Carts.Update(guestCart);
        }
        else
        {
            foreach (var guestItem in guestCart.Items)
            {
                var userItem = userCart.Items.FirstOrDefault(i => i.ProductId == guestItem.ProductId);
                if (userItem != null)
                {
                    userItem.Quantity += guestItem.Quantity;
                    _unitOfWork.CartItems.Update(userItem);
                }
                else
                {
                    guestItem.CartId = userCart.Id;
                    _unitOfWork.CartItems.Update(guestItem);
                }
            }
            
            // Apply promo from guest cart if user cart doesn't have one
            if (userCart.AppliedPromoCodeId == null && guestCart.AppliedPromoCodeId != null)
            {
                userCart.AppliedPromoCodeId = guestCart.AppliedPromoCodeId;
                _unitOfWork.Carts.Update(userCart);
            }

            // Delete the now empty guest cart
            _unitOfWork.Carts.Delete(guestCart);
        }

        await _unitOfWork.CompleteAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync(string? userId, string? guestSessionId)
    {
        IQueryable<Cart> query = _unitOfWork.Carts.GetQueryable()
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .Include(c => c.AppliedPromoCode);

        Cart? cart = null;

        if (!string.IsNullOrEmpty(userId))
        {
            cart = await query.FirstOrDefaultAsync(c => c.UserId == userId);
        }
        else if (!string.IsNullOrEmpty(guestSessionId))
        {
            cart = await query.FirstOrDefaultAsync(c => c.GuestSessionId == guestSessionId);
        }

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                GuestSessionId = userId == null ? guestSessionId : null
            };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.CompleteAsync();
            
            // Track again to get Includes loaded correctly for the new cart
            return await GetOrCreateCartAsync(userId, guestSessionId);
        }

        return cart;
    }
}
