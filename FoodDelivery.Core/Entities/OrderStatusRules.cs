using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Entities;

/// <summary>Правила переходов между статусами заказа и русские названия.</summary>
public static class OrderStatusRules
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Allowed = new()
    {
        [OrderStatus.New] = new[] { OrderStatus.Cooking, OrderStatus.Cancelled },
        [OrderStatus.Cooking] = new[] { OrderStatus.Delivering, OrderStatus.Cancelled },
        [OrderStatus.Delivering] = new[] { OrderStatus.Delivered, OrderStatus.Cancelled },
        [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    public static bool CanChange(OrderStatus from, OrderStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<OrderStatus> NextStatuses(OrderStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : Array.Empty<OrderStatus>();

    public static bool IsClosed(this OrderStatus status) =>
        status is OrderStatus.Delivered or OrderStatus.Cancelled;

    public static string ToDisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.New => "Новый",
        OrderStatus.Cooking => "Готовится",
        OrderStatus.Delivering => "В доставке",
        OrderStatus.Delivered => "Доставлен",
        OrderStatus.Cancelled => "Отменён",
        _ => status.ToString()
    };

    public static string ToDisplayName(this UserRole role) => role switch
    {
        UserRole.Admin => "Администратор",
        UserRole.Operator => "Оператор",
        UserRole.Cook => "Повар",
        UserRole.Courier => "Курьер",
        _ => role.ToString()
    };
}