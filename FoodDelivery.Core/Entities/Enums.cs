using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Entities;

/// <summary>Роль пользователя системы.</summary>
public enum UserRole
{
    Admin = 1,      // Администратор
    Operator = 2,   // Оператор (принимает заказы)
    Cook = 3,       // Повар
    Courier = 4     // Курьер
}

/// <summary>Статус заказа на доставку еды.</summary>
public enum OrderStatus
{
    New = 1,        // Новый
    Cooking = 2,    // Готовится
    Delivering = 3, // В доставке (у курьера)
    Delivered = 4,  // Доставлен
    Cancelled = 5   // Отменён
}