using FoodDelivery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FoodDelivery.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Сущности
    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Все даты хранятся в UTC; при чтении из SQLite им возвращается признак DateTimeKind.Utc.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Login).HasMaxLength(50).IsRequired();
            e.HasIndex(u => u.Login).IsUnique();
            e.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.Property(u => u.IsActive).HasDefaultValue(true); // Для 17 задания
        });

        modelBuilder.Entity<Client>(e =>
        {
            e.Property(c => c.FullName).HasMaxLength(150).IsRequired();
            e.Property(c => c.Phone).HasMaxLength(20).IsRequired();
            e.HasIndex(c => c.Phone).IsUnique();
            e.Property(c => c.Email).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.DeliveryAddress).HasMaxLength(200).IsRequired();
            e.Property(o => o.OrderDetails).HasMaxLength(1000).IsRequired();
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(o => o.TotalCost).HasPrecision(10, 2);

            // Связи
            e.HasOne(o => o.Client).WithMany(c => c.Orders).HasForeignKey(o => o.ClientId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Cook).WithMany().HasForeignKey(o => o.CookId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(o => o.Courier).WithMany().HasForeignKey(o => o.CourierId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}