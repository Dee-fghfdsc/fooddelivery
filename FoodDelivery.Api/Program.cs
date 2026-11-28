using FoodDelivery.Core.Security;
using FoodDelivery.Data;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.Core.Interfaces;
using FoodDelivery.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// База данных SQLite
string connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=fooddelivery.db";

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

builder.Services.AddControllers();

var app = builder.Build();

// Применяем миграции и заполняем пустую базу при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Создает базу, если её нет

    // Запускаем заполнение данными
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    DbInitializer.Seed(db, hasher);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/debug/orders", async (IOrderRepository repo) =>
{
    var orders = await repo.GetAllAsync(new OrderFilter());
    return orders.Select(o => new {
        o.Id,
        o.Status,
        Client = o.Client?.FullName,
        Courier = o.Courier?.FullName,
        Cook = o.Cook?.FullName
    });
});
app.Run();