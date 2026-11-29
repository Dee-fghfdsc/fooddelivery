using System;
using System.ComponentModel.DataAnnotations; // Для валидации

namespace FoodDelivery.Core.Entities;

public class User
{
    public int Id { get; set; }

    // Логин обязателен, от 3 до 50 символов
    [Required(ErrorMessage = "Логин обязателен")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов")]
    public string Login { get; set; } = string.Empty;

    // Пароли мы не валидируем здесь, так как они хешируются в сервисе/репозитории
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;

    // ФИО обязательно
    [Required(ErrorMessage = "ФИО обязательно")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО должно быть от 3 до 150 символов")]
    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;
}