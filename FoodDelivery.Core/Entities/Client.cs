using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // <-- Добавили эту строку для валидации
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Entities;

public class Client
{
    public int Id { get; set; }

    // Проверяем, что ФИО обязательно и имеет длину от 3 до 150 символов
    [Required(ErrorMessage = "ФИО обязательно")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО: от 3 до 150 символов")]
    public string FullName { get; set; } = string.Empty;

    // Проверяем, что телефон обязателен и соответствует формату
    [Required(ErrorMessage = "Укажите телефон")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    [StringLength(20, ErrorMessage = "Телефон не должен превышать 20 символов")]
    public string Phone { get; set; } = string.Empty;

    // Проверяем формат email (если он передан)
    [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
    [StringLength(100)]
    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Order> Orders { get; set; } = new();
}