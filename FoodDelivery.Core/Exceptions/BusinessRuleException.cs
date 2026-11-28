namespace FoodDelivery.Core.Exceptions;

public class BusinessRuleException : Exception
{
    // Конструктор для одной строки
    public BusinessRuleException(string message) : base(message) { }

    // Новый конструктор для двух аргументов (сущность, id), если понадобится
    public BusinessRuleException(string entityName, int id)
        : base($"Нарушено бизнес-правило для «{entityName}» с идентификатором {id}.") { }
}