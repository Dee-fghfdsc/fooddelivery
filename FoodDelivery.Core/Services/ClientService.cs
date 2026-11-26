using FoodDelivery.Core.Contracts;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Exceptions;
using FoodDelivery.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Services;

public class ClientService
{
    private readonly IClientRepository _clients;

    public ClientService(IClientRepository clients)
    {
        _clients = clients;
    }

    public async Task<List<Client>> GetAllAsync(string search)
    {
        return await _clients.GetAllAsync(search);
    }

    public async Task<Client> GetByIdAsync(int id)
    {
        Client client = await _clients.GetByIdAsync(id);
        if (client == null)
        {
            throw new NotFoundException("Клиент", id);
        }
        return client;
    }

    public async Task<Client> CreateAsync(CreateClientDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
        {
            throw new BusinessRuleException("Укажите ФИО клиента.");
        }

        string phone = PhoneNormalizer.Normalize(dto.Phone);

        Client existingClient = await _clients.GetByPhoneAsync(phone);
        if (existingClient != null)
        {
            throw new BusinessRuleException("Клиент с телефоном " + phone + " уже зарегистрирован.");
        }

        Client client = new Client();
        client.FullName = dto.FullName.Trim();
        client.Phone = phone;

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            client.Email = dto.Email.Trim();
        }

        await _clients.AddAsync(client);
        return client;
    }
}