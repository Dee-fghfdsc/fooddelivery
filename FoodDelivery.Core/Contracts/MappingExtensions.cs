using FoodDelivery.Core.Entities;

namespace FoodDelivery.Core.Contracts;

/// <summary>Сопоставление сущностей предметной области и объектов передачи данных (DTO).</summary>
public static class MappingExtensions
{
    public static ClientDto ToDto(this Client c) =>
        new(c.Id, c.FullName, c.Phone, c.Email);

    public static UserDto ToDto(this User u) =>
        new(u.Id, u.Login, u.FullName, u.Role);

    public static OrderDto ToDto(this Order o) => new(
        o.Id,
        o.CreatedAt,
        o.ClientId,
        o.Client?.FullName ?? string.Empty,
        o.Client?.Phone ?? string.Empty,
        o.DeliveryAddress,
        o.OrderDetails,
        o.Status,
        o.Status.ToDisplayName(),
        o.CookId,
        o.Cook?.FullName,
        o.CourierId,
        o.Courier?.FullName,
        o.TotalCost,
        o.DeliveredAt);
}