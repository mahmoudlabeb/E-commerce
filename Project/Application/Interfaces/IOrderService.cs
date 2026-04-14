using Project.Application.Common;
using Project.Application.DTOs.Order;

namespace Project.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> PlaceOrderAsync(string userId, PlaceOrderDto dto);
    Task<OrderDto?> GetOrderByIdAsync(int id, string userId, bool isAdmin);
    Task<PagedResponseDto<OrderDto>> GetUserOrdersAsync(string userId, PagedRequestDto request);
    Task<bool> CancelOrderAsync(int id, string userId);
    Task<bool> UpdateOrderStatusAsync(int id, string status);
}
