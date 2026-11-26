using System.ComponentModel.DataAnnotations;
using FoodDelivery.Core.Entities;

namespace FoodDelivery.Core.Contracts;

// --------- Клиенты ---------
public record ClientDto(int Id, string FullName, string Phone, string? Email);

public record CreateClientDto(
    [Required(ErrorMessage = "Укажите ФИО клиента")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО: от 3 до 150 символов")]
    string FullName,

    [Required(ErrorMessage = "Укажите телефон")]
    string Phone,

    [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
    string? Email);

// --------- Заказы ---------
public record OrderDto(
    int Id,
    DateTime CreatedAt,
    int ClientId,
    string ClientName,
    string ClientPhone,
    string DeliveryAddress,
    string OrderDetails,
    OrderStatus Status,
    string StatusName,
    int? CookId,
    string? CookName,
    int? CourierId,
    string? CourierName,
    decimal? TotalCost,
    DateTime? DeliveredAt);

public record CreateOrderDto(
    [Range(1, int.MaxValue, ErrorMessage = "Выберите клиента")]
    int ClientId,

    [Required(ErrorMessage = "Укажите адрес доставки")]
    [StringLength(200)]
    string DeliveryAddress,

    [Required(ErrorMessage = "Опишите состав заказа")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Описание заказа: от 5 до 1000 символов")]
    string OrderDetails);

public record ChangeStatusDto(OrderStatus Status, decimal? TotalCost);

public record AssignEmployeeDto(
    [Range(1, int.MaxValue, ErrorMessage = "Выберите сотрудника")]
    int EmployeeId);

public record OrderStatisticsDto(
    int Total,
    int Open,
    int Completed,
    decimal Revenue,
    decimal AverageCost,
    double AverageDeliveryDays);

// --------- Пользователи и вход ---------
public record UserDto(int Id, string Login, string FullName, UserRole Role);

public record CreateUserDto(
    [Required(ErrorMessage = "Укажите логин")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин: от 3 до 50 символов")]
    string Login,

    [Required(ErrorMessage = "Укажите пароль")]
    string Password,

    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО: от 3 до 150 символов")]
    string FullName,

    UserRole Role);

public record LoginRequestDto(
    [Required(ErrorMessage = "Введите логин")]
    string Login,

    [Required(ErrorMessage = "Введите пароль")]
    string Password);

public record LoginResponseDto(string Token, DateTime ExpiresAt, UserDto User);

// --------- Обмен данными ---------
public record ImportCsvDto(
    [Required(ErrorMessage = "Вставьте текст CSV")]
    string Content);

public record ImportResultDto(int Imported, int Skipped, List<string> Errors);