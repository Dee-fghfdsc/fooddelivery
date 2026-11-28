using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Security;

namespace FoodDelivery.Data;

/// <summary>Заполняет пустую базу демонстрационными данными.</summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext db, IPasswordHasher hasher)
    {
        if (db.Users.Any())
            return; // база уже заполнена

        User NewUser(string login, string password, string fullName, UserRole role)
        {
            var (hash, salt) = hasher.HashPassword(password);
            return new User
            {
                Login = login,
                PasswordHash = hash,
                PasswordSalt = salt,
                FullName = fullName,
                Role = role,
                IsActive = true
            };
        }

        // Пользователи
        var admin = NewUser("admin", "Admin123", "Администратор системы", UserRole.Admin);
        var manager = NewUser("manager", "Manager123", "Орлова Анна Сергеевна", UserRole.Operator);
        var cook = NewUser("cook1", "Cook123", "Петров Пётр Петрович", UserRole.Cook);
        var courier = NewUser("courier1", "Courier123", "Сидоров Семён Семёнович", UserRole.Courier);

        db.Users.AddRange(admin, manager, cook, courier);

        // Клиенты
        var ivanov = new Client { FullName = "Иванов Иван Иванович", Phone = "+79001112233", Email = "ivanov@example.com" };
        var smirnova = new Client { FullName = "Смирнова Ольга Петровна", Phone = "+79004445566" };
        var kuznetsov = new Client { FullName = "Кузнецов Алексей Викторович", Phone = "+79007778899", Email = "kuznetsov@example.com" };

        db.Clients.AddRange(ivanov, smirnova, kuznetsov);

        static DateTime At(int month, int day, int hour) => new(2026, month, day, hour, 0, 0, DateTimeKind.Utc);

        // Заказы
        db.Orders.AddRange(
            new Order
            {
                Client = ivanov,
                OrderDetails = "Пицца Пепперони, Кола 1л",
                DeliveryAddress = "ул. Ленина, д. 5, кв. 10",
                Status = OrderStatus.New,
                Cook = cook,
                Courier = courier,
                TotalCost = 1500m,
                CreatedAt = At(9, 1, 10)
            },
            new Order
            {
                Client = smirnova,
                OrderDetails = "Суши сет Филадельфия",
                DeliveryAddress = "пр. Мира, д. 12, офис 3",
                Status = OrderStatus.Delivered,
                Cook = cook,
                Courier = courier,
                TotalCost = 2500m,
                CreatedAt = At(9, 3, 12),
                DeliveredAt = At(9, 3, 13)
            },
            new Order
            {
                Client = kuznetsov,
                OrderDetails = "Бургер Классический, Картофель фри",
                DeliveryAddress = "ул. Гагарина, д. 8",
                Status = OrderStatus.Cooking,
                Cook = cook,
                Courier = courier,
                TotalCost = 1200m,
                CreatedAt = At(9, 10, 9)
            },
            new Order
            {
                Client = ivanov,
                OrderDetails = "Паста Карбонара",
                DeliveryAddress = "ул. Ленина, д. 5, кв. 10",
                Status = OrderStatus.Cancelled,
                TotalCost = 900m,
                CreatedAt = At(9, 12, 15)
            },
            new Order
            {
                Client = smirnova,
                OrderDetails = "Салат Цезарь",
                DeliveryAddress = "пр. Мира, д. 12, офис 3",
                Status = OrderStatus.New,
                TotalCost = 600m,
                CreatedAt = At(9, 14, 8)
            },
             new Order
             {
                 Client = kuznetsov,
                 OrderDetails = "Стейк Рибай, Вино красное",
                 DeliveryAddress = "ул. Гагарина, д. 8",
                 Status = OrderStatus.Cooking,
                 Cook = cook,
                 Courier = courier,
                 TotalCost = 4500m,
                 CreatedAt = At(9, 16, 18)
             }
        );

        db.SaveChanges();
    }
}