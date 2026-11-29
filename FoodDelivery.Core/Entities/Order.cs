using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Для валидации
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Entities;

public class Order
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Проверяем, что клиент выбран (ID не 0)
    [Required(ErrorMessage = "Не указан клиент")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    // Адрес доставки обязателен, не длиннее 200 символов
    [Required(ErrorMessage = "Адрес доставки обязателен")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Адрес должен быть от 5 до 200 символов")]
    public string DeliveryAddress { get; set; } = string.Empty;

    // Состав заказа обязателен
    [Required(ErrorMessage = "Укажите состав заказа")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Состав заказа должен быть от 3 до 1000 символов")]
    public string OrderDetails { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public int? CookId { get; set; }
    public User? Cook { get; set; }

    public int? CourierId { get; set; }
    public User? Courier { get; set; }

    // Стоимость должна быть положительной
    [Range(0.01, 1000000, ErrorMessage = "Стоимость должна быть больше нуля")]
    public decimal? TotalCost { get; set; }

    public DateTime? DeliveredAt { get; set; }
}