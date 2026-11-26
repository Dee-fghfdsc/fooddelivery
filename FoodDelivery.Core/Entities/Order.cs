using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public string DeliveryAddress { get; set; } = string.Empty;
    public string OrderDetails { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public int? CookId { get; set; }
    public User? Cook { get; set; }

    public int? CourierId { get; set; }
    public User? Courier { get; set; }

    public decimal? TotalCost { get; set; }
    public DateTime? DeliveredAt { get; set; }
}