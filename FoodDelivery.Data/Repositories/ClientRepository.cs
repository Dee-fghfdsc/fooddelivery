using Microsoft.EntityFrameworkCore;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Data.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _db;
    public ClientRepository(AppDbContext db) => _db = db;

    public async Task<List<Client>> GetAllAsync(string? search = null)
    {
        IQueryable<Client> query = _db.Clients;
        if (!string.IsNullOrWhiteSpace(search))
        {
            string s = search.Trim();
            query = query.Where(c => c.FullName.Contains(s) || c.Phone.Contains(s));
        }
        return await query.OrderBy(c => c.FullName).ToListAsync();
    }

    public Task<Client?> GetByIdAsync(int id) => _db.Clients.FirstOrDefaultAsync(c => c.Id == id);
    public Task<Client?> GetByPhoneAsync(string phone) => _db.Clients.FirstOrDefaultAsync(c => c.Phone == phone);
    public async Task<HashSet<string>> GetAllPhonesAsync() => (await _db.Clients.Select(c => c.Phone).ToListAsync()).ToHashSet();

    public async Task AddAsync(Client client)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Client> clients)
    {
        _db.Clients.AddRange(clients);
        await _db.SaveChangesAsync();
    }
}