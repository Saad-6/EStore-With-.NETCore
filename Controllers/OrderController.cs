using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderRepository _orderService;
    private readonly ILogRepository _logRepository;

    public OrderController(IOrderRepository orderService, ILogRepository logRepository)
    {
        _orderService = orderService;
        _logRepository = logRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto orderDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var response =  await _orderService.CreateOrderAsync(orderDto);
            if(!response.Success)
            {
                return BadRequest(response.Error);
            }

            // Check if response data is payment intent (for card payments) or order entity (for COD)
            if (response.Data is OrderEntity order)
            {
                // COD order - return the order entity
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            }
            else
            {
                // Card payment - return the payment intent data (contains ClientSecret)
                return Ok(response.Data);
            }
        }
        catch (Exception ex)
        {
            await _logRepository.LogAsync($"Error creating order: {ex}");
            return StatusCode(500, "An error occurred while processing your order.");
        }
    }
    [HttpGet("user/{id}")]
    public async Task<IActionResult> GetUserOrders([FromRoute]string id, int page = 1, int size = 5)
    {
        var (orders, totalCount) = await _orderService.GetUserOrders(id, page, size);
        var response = new
        {
            Orders = orders,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = size
        };
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] UpdateOrderStatusDto status)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var success = await _orderService.UpdateOrderStatus(id, status.Status);
        if (!success)
        {
            return NotFound();
        }
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllOrders([FromQuery] Status? status, [FromQuery] int page = 1, [FromQuery] int size = 5)
    {
        var (orders, totalCount) = await _orderService.GetAllAsync(status ?? Status.All, page, size);
        var response = new
        {
            Orders = orders,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = size
        };
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(string id)
    {
        var orders = await _orderService.GetOrderByParamsAsync(id);
        if (orders == null)
        {
            return NotFound();
        }
        return Ok(orders);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("cleanup-abandoned")]
    public async Task<IActionResult> CleanupAbandonedPayments([FromQuery] int expiryMinutes = 30)
    {
        try
        {
            var cancelledCount = await _orderService.CancelAbandonedPaymentsAsync(expiryMinutes);
            return Ok(new {
                message = $"Successfully cancelled {cancelledCount} abandoned payment orders",
                cancelledCount = cancelledCount
            });
        }
        catch (Exception ex)
        {
            await _logRepository.LogAsync($"Error cleaning up abandoned payments: {ex}");
            return StatusCode(500, "An error occurred while cleaning up abandoned payments.");
        }
    }
}
