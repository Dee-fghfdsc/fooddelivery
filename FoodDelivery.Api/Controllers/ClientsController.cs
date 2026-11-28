using FoodDelivery.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientRepository _clients;

    public ClientsController(IClientRepository clients)
    {
        _clients = clients;
    }

    /// <summary>Список клиентов с поиском по ФИО или телефону.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetAll([FromQuery] string? search)
    {
        var clients = await _clients.GetAllAsync(search);
        return Ok(clients);
    }

    /// <summary>Получить клиента по ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Client>> GetById(int id)
    {
        var client = await _clients.GetByIdAsync(id);
        if (client == null)
            throw new NotFoundException($"Клиент с идентификатором {id} не найден.");


        return Ok(client);
    }

    /// <summary>Создать нового клиента.</summary>
    [HttpPost]
    public async Task<ActionResult<Client>> Create([FromBody] Client client)
    {
        await _clients.AddAsync(client);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
    }
}