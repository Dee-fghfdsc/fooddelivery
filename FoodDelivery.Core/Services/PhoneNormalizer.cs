using FoodDelivery.Core.Exceptions;
using System.Linq;

namespace FoodDelivery.Core.Services;

/// <summary>Нормализация телефонных номеров.</summary>
public static class PhoneNormalizer
{
    public static string Normalize(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            phone = string.Empty;
        }

        // Оставляем только цифры
        string digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.Length == 10)
        {
            digits = "7" + digits;
        }
        else if (digits.Length == 11 && digits[0] == '8')
        {
            digits = "7" + digits.Substring(1);
        }

        if (digits.Length != 11 || digits[0] != '7')
        {
            throw new BusinessRuleException("Некорректный номер телефона: " + phone);
        }

        return "+" + digits;
    }
}