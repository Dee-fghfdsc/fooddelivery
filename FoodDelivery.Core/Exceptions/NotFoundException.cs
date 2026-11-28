namespace FoodDelivery.Core.Exceptions;

public class NotFoundException : Exception
{
    // Конструктор для одной строки (как мы делали раньше)
    public NotFoundException(string message) : base(message) { }

    // Новый конструктор для двух аргументов (сущность, id)
    public NotFoundException(string entityName, int id)
        : base($"Объект «{entityName}» с идентификатором {id} не найден.") { }
}