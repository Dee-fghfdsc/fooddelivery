using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Core.Exceptions;

/// <summary>Базовое исключение предметной области.</summary>
public abstract class FoodDeliveryException : Exception
{
    protected FoodDeliveryException(string message) : base(message) { }
}

/// <summary>Объект не найден (HTTP 404).</summary>
public class NotFoundException : FoodDeliveryException
{
    public NotFoundException(string entityName, object key)
        : base($"Объект «{entityName}» с идентификатором {key} не найден.") { }
}

/// <summary>Нарушено бизнес-правило (HTTP 400).</summary>
public class BusinessRuleException : FoodDeliveryException
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Неверный логин или пароль (HTTP 401).</summary>
public class AuthenticationFailedException : FoodDeliveryException
{
    public AuthenticationFailedException() : base("Неверный логин или пароль.") { }
}