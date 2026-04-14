namespace Project.Application.DTOs.Cart;

public class CartDto
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string? GuestSessionId { get; set; }
    public int? AppliedPromoCodeId { get; set; }
    public string? AppliedPromoCode { get; set; }
    public List<CartItemDto> Items { get; set; } = [];
    public decimal SubTotal => Items.Sum(i => i.LineTotal);
    public decimal DiscountAmount { get; set; }
    public decimal Total => Math.Max(0, SubTotal - DiscountAmount);
}

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class AddToCartDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateCartItemDto
{
    public int Quantity { get; set; }
}

public class CheckoutSummaryDto
{
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal Total { get; set; }
}
