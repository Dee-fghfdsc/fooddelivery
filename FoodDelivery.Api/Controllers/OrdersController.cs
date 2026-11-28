using FoodDelivery.Core.Exceptions;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Exceptions;
using FoodDelivery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orders;

    public OrdersController(IOrderRepository orders)
    {
        _orders = orders;
    }

    /// <summary>Список заказов с фильтрацией по статусу и курьеру.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll(
        [FromQuery] OrderStatus? status,
        [FromQuery] int? courierId,
        [FromQuery] string? search)
    {
        var filter = new OrderFilter
        {
            Status = status,
            CourierId = courierId,
            Search = search
        };
        var orders = await _orders.GetAllAsync(filter);
        return Ok(orders);
    }

    /// <summary>Получить заказ по ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) throw new NotFoundException($"Объект «Заказ» с идентификатором {id} не найден.");
        return Ok(order);
    }

    /// <summary>Создать новый заказ.</summary>
    [HttpPost]
    public async Task<ActionResult<Order>> Create([FromBody] Order order)
    {
        await _orders.AddAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>Изменить статус заказа.</summary>
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<Order>> ChangeStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) return NotFound();

        order.Status = dto.Status;
        if (dto.Status == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.UtcNow;

        await _orders.UpdateAsync(order);
        return Ok(order);
    }

    /// <summary>Назначить курьера на заказ.</summary>
    [HttpPut("{id:int}/courier")]
    public async Task<ActionResult<Order>> AssignCourier(int id, [FromBody] AssignCourierDto dto)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) return NotFound();

        order.CourierId = dto.CourierId;
        await _orders.UpdateAsync(order);
        return Ok(order);
    }
}

// Вспомогательные классы для приема данных из JSON (DTO)
public class UpdateStatusDto
{
    public OrderStatus Status { get; set; }
}

public class AssignCourierDto
{
    public int? CourierId { get; set; }
}