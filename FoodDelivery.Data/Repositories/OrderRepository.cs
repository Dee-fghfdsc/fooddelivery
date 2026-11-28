using Microsoft.EntityFrameworkCore;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public async Task<List<Order>> GetAllAsync(OrderFilter filter)
    {
        IQueryable<Order> query = _db.Orders
            .Include(o => o.Client)
            .Include(o => o.Courier)
            .Include(o => o.Cook); // Подтягиваем повара

        if (filter.Status.HasValue)
            query = query.Where(o => o.Status == filter.Status.Value);

        if (filter.CourierId.HasValue)
            query = query.Where(o => o.CourierId == filter.CourierId.Value);

        if (filter.CookId.HasValue) // Добавил фильтр по повару, раз он есть в OrderFilter
            query = query.Where(o => o.CookId == filter.CookId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string s = filter.Search.Trim();
            query = query.Where(o => o.OrderDetails.Contains(s)
                || o.Client!.FullName.Contains(s)
                || o.Client!.Phone.Contains(s));
        }
        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public Task<Order?> GetByIdAsync(int id) =>
        _db.Orders
            .Include(o => o.Client)
            .Include(o => o.Courier)
            .Include(o => o.Cook)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AddAsync(Order order)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        _db.Orders.Update(order);
        await _db.SaveChangesAsync();
    }
}