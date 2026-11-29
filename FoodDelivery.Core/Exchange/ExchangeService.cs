using FoodDelivery.Core.Contracts;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Core.Exchange;

public class ExchangeService
{
    private readonly IClientRepository _clients;

    public ExchangeService(IClientRepository clients)
    {
        _clients = clients;
    }

    public async Task<ImportResultDto> ImportClientsAsync(string csv)
    {
        // Какие телефоны уже есть в базе
        var existingPhones = await _clients.GetAllPhonesAsync();

        // Разбираем файл: получаем хороших клиентов и список ошибок
        var (clients, errors) = ClientCsvImporter.Parse(csv, existingPhones);

        // Хороших сохраняем в базу
        if (clients.Count > 0)
            await _clients.AddRangeAsync(clients);

        // Отчёт: сколько загружено, сколько пропущено, какие ошибки
        return new ImportResultDto(clients.Count, errors.Count, errors);
    }
}