using System.Text;
using FoodDelivery.Core.Contracts; // Здесь лежат ImportResultDto и ImportCsvDto
using FoodDelivery.Core.Exceptions; // Здесь лежит BusinessRuleException
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Core.Exchange;

// Добавляем этот record, если его не было (он нужен для возврата файла из API)
public record ExportFile(byte[] Content, string ContentType, string FileName);

public class ExchangeService
{
    private readonly IClientRepository _clients;
    private readonly IOrderRepository _orders;

    public ExchangeService(IClientRepository clients, IOrderRepository orders)
    {
        _clients = clients;
        _orders = orders;
    }

    // Твой старый метод импорта
    public async Task<ImportResultDto> ImportClientsAsync(string csv)
    {
        var existingPhones = await _clients.GetAllPhonesAsync();
        var (clients, errors) = ClientCsvImporter.Parse(csv, existingPhones);

        if (clients.Count > 0)
            await _clients.AddRangeAsync(clients);

        return new ImportResultDto(clients.Count, errors.Count, errors);
    }

    // Новый метод экспорта
    public async Task<ExportFile> ExportOrdersAsync(string format)
    {
        // Так как OrderFilter нет, вызываем метод репозитория без параметров
        // (Проверь, как называется метод в твоем IOrderRepository: GetAllAsync, GetListAsync и т.д.)
        var orders = (await _orders.GetAllAsync(new OrderFilter()))
            .Select(r => r.ToDto()) // Убедись, что у тебя есть метод расширения ToDto() для Order
            .ToList();

        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmm");

        return format.ToLowerInvariant() switch
        {
            "csv" => new ExportFile(
                Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(OrderExporter.ToCsv(orders))).ToArray(),
                "text/csv", $"orders-{stamp}.csv"),

            "json" => new ExportFile(
                Encoding.UTF8.GetBytes(OrderExporter.ToJson(orders)),
                "application/json", $"orders-{stamp}.json"),

            "xml" => new ExportFile(
                Encoding.UTF8.GetBytes(OrderExporter.ToXml(orders)),
                "application/xml", $"orders-{stamp}.xml"),

            _ => throw new BusinessRuleException("Поддерживаемые форматы выгрузки: csv, json, xml.")
        };
    }
}