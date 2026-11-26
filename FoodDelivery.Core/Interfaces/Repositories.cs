using FoodDelivery.Core.Entities;

namespace FoodDelivery.Core.Interfaces;

/// <summary>Параметры отбора заказов.</summary>
public class OrderFilter
{
    public OrderStatus? Status { get; set; }
    public int? CookId { get; set; }
    public int? CourierId { get; set; }
    public string? Search { get; set; }
}

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync(string? search = null);
    Task<Client?> GetByIdAsync(int id);
    Task<Client?> GetByPhoneAsync(string phone);
    Task<HashSet<string>> GetAllPhonesAsync();
    Task AddAsync(Client client);
    Task AddRangeAsync(IEnumerable<Client> clients);
}

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync(OrderFilter filter);
    Task<Order?> GetByIdAsync(int id);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetCooksAsync(); // Вместо мастеров у нас повара
    Task<List<User>> GetCouriersAsync(); // Добавили курьеров
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByLoginAsync(string login);
    Task AddAsync(User user);
}