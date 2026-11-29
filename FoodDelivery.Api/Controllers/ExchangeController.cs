using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Core.Contracts;
using FoodDelivery.Core.Exchange;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/exchange")]
public class ExchangeController : ControllerBase
{
    private readonly ExchangeService _service;

    public ExchangeController(ExchangeService service)
    {
        _service = service;
    }

    /// <summary>Импорт клиентов из CSV-текста (заголовок: ФИО;Телефон;Email).</summary>
    [HttpPost("clients/import")]
    public Task<ImportResultDto> ImportClients(ImportCsvDto dto) =>
        _service.ImportClientsAsync(dto.Content);

    [HttpGet("orders/export")]
    public async Task<ActionResult> ExportOrders([FromQuery] string format = "csv")
    {
        var file = await _service.ExportOrdersAsync(format);
        return File(file.Content, file.ContentType, file.FileName);
    }
}