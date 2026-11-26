using FoodDelivery.Core.Contracts;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Exceptions;
using FoodDelivery.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Services;

public class OrderService
{
    private readonly IOrderRepository _orders;
    private readonly IClientRepository _clients;
    private readonly IUserRepository _users;

    public OrderService(IOrderRepository orders, IClientRepository clients, IUserRepository users)
    {
        _orders = orders;
        _clients = clients;
        _users = users;
    }

    public async Task<List<Order>> GetAllAsync(OrderFilter filter)
    {
        return await _orders.GetAllAsync(filter);
    }

    public async Task<Order> GetByIdAsync(int id)
    {
        Order order = await _orders.GetByIdAsync(id);
        if (order == null)
        {
            throw new NotFoundException("Заказ", id);
        }
        return order;
    }

    public async Task<Order> CreateAsync(CreateOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DeliveryAddress) || string.IsNullOrWhiteSpace(dto.OrderDetails))
        {
            throw new BusinessRuleException("Укажите адрес доставки и состав заказа.");
        }

        if (dto.OrderDetails.Trim().Length < 5)
        {
            throw new BusinessRuleException("Описание заказа должно содержать не менее 5 символов.");
        }

        Client client = await _clients.GetByIdAsync(dto.ClientId);
        if (client == null)
        {
            throw new NotFoundException("Клиент", dto.ClientId);
        }

        Order order = new Order();
        order.ClientId = client.Id;
        order.Client = client;
        order.DeliveryAddress = dto.DeliveryAddress.Trim();
        order.OrderDetails = dto.OrderDetails.Trim();
        order.Status = OrderStatus.New;
        order.CreatedAt = DateTime.UtcNow;

        await _orders.AddAsync(order);
        return order;
    }

    public async Task<Order> ChangeStatusAsync(int id, OrderStatus newStatus, decimal? cost)
    {
        Order order = await GetByIdAsync(id);

        if (!OrderStatusRules.CanChange(order.Status, newStatus))
        {
            throw new BusinessRuleException("Нельзя перевести заказ из статуса «" + order.Status.ToDisplayName() + "» в статус «" + newStatus.ToDisplayName() + "».");
        }

        if (newStatus == OrderStatus.Cooking && order.CookId == null)
        {
            throw new BusinessRuleException("Перед началом готовки назначьте повара.");
        }

        if (newStatus == OrderStatus.Delivered)
        {
            if (cost == null || cost <= 0)
            {
                throw new BusinessRuleException("Для завершения заказа укажите итоговую стоимость больше 0.");
            }
            order.TotalCost = cost;
            order.DeliveredAt = DateTime.UtcNow;
        }

        order.Status = newStatus;
        await _orders.UpdateAsync(order);
        return order;
    }

    public async Task<Order> AssignCookAsync(int id, int cookId)
    {
        Order order = await GetByIdAsync(id);
        if (order.Status.IsClosed())
        {
            throw new BusinessRuleException("Нельзя назначить повара на закрытый заказ.");
        }

        User cook = await _users.GetByIdAsync(cookId);
        if (cook == null)
        {
            throw new NotFoundException("Пользователь", cookId);
        }

        if (cook.Role != UserRole.Cook || !cook.IsActive)
        {
            throw new BusinessRuleException("Назначить можно только активного пользователя с ролью «Повар».");
        }

        order.CookId = cook.Id;
        order.Cook = cook;
        await _orders.UpdateAsync(order);
        return order;
    }

    public async Task<Order> AssignCourierAsync(int id, int courierId)
    {
        Order order = await GetByIdAsync(id);
        if (order.Status != OrderStatus.Delivering)
        {
            throw new BusinessRuleException("Курьера можно назначить только на заказ в статусе 'В доставке'.");
        }

        User courier = await _users.GetByIdAsync(courierId);
        if (courier == null)
        {
            throw new NotFoundException("Пользователь", courierId);
        }

        if (courier.Role != UserRole.Courier || !courier.IsActive)
        {
            throw new BusinessRuleException("Назначить можно только активного пользователя с ролью «Курьер».");
        }

        order.CourierId = courier.Id;
        order.Courier = courier;
        await _orders.UpdateAsync(order);
        return order;
    }
}