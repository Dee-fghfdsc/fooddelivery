using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;

    public UsersController(IUserRepository users)
    {
        _users = users;
    }

    /// <summary>Список всех пользователей.</summary>
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        var users = await _users.GetAllAsync();
        return Ok(users);
    }

    /// <summary>Список курьеров для назначения на заказ.</summary>
    [HttpGet("couriers")]
    public async Task<ActionResult<List<User>>> GetCouriers()
    {
        var couriers = await _users.GetCouriersAsync();
        return Ok(couriers);
    }
}