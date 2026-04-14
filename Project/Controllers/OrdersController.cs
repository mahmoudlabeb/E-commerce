using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Common;
using Project.Application.DTOs.Order;
using Project.Application.Interfaces;

namespace Project.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto dto)
    {
        try
        {
            var result = await _orderService.PlaceOrderAsync(UserId, dto);
            return Ok(ApiResponse<OrderDto>.Success(result, "Order placed successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<OrderDto>.Failure(ex.Message));
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders([FromQuery] PagedRequestDto request)
    {
        var result = await _orderService.GetUserOrdersAsync(UserId, request);
        return Ok(ApiResponse<PagedResponseDto<OrderDto>>.Success(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var isAdmin = User.IsInRole(RoleConstants.Admin);
        var result = await _orderService.GetOrderByIdAsync(id, UserId, isAdmin);
        
        if (result == null)
            return NotFound(ApiResponse<OrderDto>.NotFound());

        return Ok(ApiResponse<OrderDto>.Success(result));
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var success = await _orderService.CancelOrderAsync(id, UserId);
            if (!success) return NotFound(ApiResponse<bool>.NotFound());
            
            return Ok(ApiResponse<bool>.Success(true, "Order cancelled successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Failure(ex.Message));
        }
    }
}
