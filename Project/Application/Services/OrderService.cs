using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Project.Application.Common;
using Project.Application.DTOs.Order;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;
using Project.Domain.Interfaces;

namespace Project.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICartService _cartService;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper, ICartService cartService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cartService = cartService;
    }

    public async Task<OrderDto> PlaceOrderAsync(string userId, PlaceOrderDto dto)
    {
        var cart = await _unitOfWork.Carts.GetQueryable()
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .Include(c => c.AppliedPromoCode)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty.");

        // Start Transaction
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var subTotal = cart.Items.Sum(i => i.LineTotal);
            var discount = 0m;

            if (cart.AppliedPromoCode != null && cart.AppliedPromoCode.IsValid)
            {
                discount = (subTotal * cart.AppliedPromoCode.DiscountPercentage) / 100;
                
                // Increment Usage
                cart.AppliedPromoCode.CurrentUsage++;
                _unitOfWork.PromoCodes.Update(cart.AppliedPromoCode);
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                SubTotal = subTotal,
                DiscountAmount = discount,
                TotalAmount = subTotal - discount,
                Status = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                ShippingAddress = dto.ShippingAddress,
                PaymentMethod = dto.PaymentMethod,
                Items = cart.Items.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice
                }).ToList()
            };

            // Deduct Stock
            foreach (var item in cart.Items)
            {
                if (item.Product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product: {item.Product.Name}");

                item.Product.StockQuantity -= item.Quantity;
                _unitOfWork.Products.Update(item.Product);
            }

            await _unitOfWork.Orders.AddAsync(order);
            
            // Clear Cart
            foreach (var ci in cart.Items.ToList())
                _unitOfWork.CartItems.Delete(ci);
            
            cart.AppliedPromoCodeId = null;
            _unitOfWork.Carts.Update(cart);

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return _mapper.Map<OrderDto>(order);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id, string userId, bool isAdmin)
    {
        var query = _unitOfWork.Orders.GetQueryable()
            .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();

        if (!isAdmin)
            query = query.Where(o => o.UserId == userId);

        var order = await query.FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : _mapper.Map<OrderDto>(order);
    }

    public async Task<PagedResponseDto<OrderDto>> GetUserOrdersAsync(string userId, PagedRequestDto request)
    {
        var query = _unitOfWork.Orders.GetQueryable()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .AsQueryable();

        var count = await query.CountAsync();
        var items = await query
            .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagedResponseDto<OrderDto>(items, count, request.PageNumber, request.PageSize);
    }

    public async Task<bool> CancelOrderAsync(int id, string userId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null || order.UserId != userId) return false;

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be canceled.");

        order.Status = OrderStatus.Cancelled;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<bool> UpdateOrderStatusAsync(int id, string status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null) return false;

        if (Enum.TryParse<OrderStatus>(status, true, out var newStatus))
        {
            order.Status = newStatus;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        return false;
    }
}
