using System.ComponentModel.DataAnnotations;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Exceptions;
using FoodDelivery.Core.Services;

namespace FoodDelivery.Core.Exchange;

/// <summary>
/// Импорт клиентов из CSV (разделитель «;», кодировка UTF-8).
/// Сопоставление: ФИО → Client.FullName, Телефон → Client.Phone (нормализуется),
/// Email → Client.Email.
/// </summary>
public static class ClientCsvImporter
{
    public const string Header = "ФИО;Телефон;Email";

    public static (List<Client> Clients, List<string> Errors) Parse(
        string csv, ISet<string> existingPhones)
    {
        var clients = new List<Client>();
        var errors = new List<string>();
        string[] lines = csv.Replace("\r\n", "\n").Split('\n');

        if (!IsHeader(lines[0]))
        {
            errors.Add($"Первая строка файла должна быть заголовком: {Header}");
            return (clients, errors);
        }

        var knownPhones = new HashSet<string>(existingPhones);
        var emailValidator = new EmailAddressAttribute();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
                continue;

            int lineNumber = i + 1;
            string[] cells = line.Split(';');
            if (cells.Length < 2)
            {
                errors.Add($"Строка {lineNumber}: ожидается не менее 2 полей, получено {cells.Length}.");
                continue;
            }

            string fullName = cells[0].Trim();
            if (fullName.Length < 3 || fullName.Length > 150)
            {
                errors.Add($"Строка {lineNumber}: ФИО должно содержать от 3 до 150 символов.");
                continue;
            }

            string phone;
            try
            {
                phone = PhoneNormalizer.Normalize(cells[1]);
            }
            catch (BusinessRuleException ex)
            {
                errors.Add($"Строка {lineNumber}: {ex.Message}");
                continue;
            }

            string? email = cells.Length > 2 && !string.IsNullOrWhiteSpace(cells[2])
                ? cells[2].Trim() : null;
            if (email is not null && (email.Length > 100 || !emailValidator.IsValid(email)))
            {
                errors.Add($"Строка {lineNumber}: некорректный Email «{email}».");
                continue;
            }

            // Дубликат проверяем последним: телефон «занимается» только у принятой строки
            if (!knownPhones.Add(phone))
            {
                errors.Add($"Строка {lineNumber}: телефон {phone} уже есть в базе или повторяется в файле.");
                continue;
            }

            clients.Add(new Client { FullName = fullName, Phone = phone, Email = email });
        }

        return (clients, errors);
    }

    private static bool IsHeader(string line)
    {
        string[] cells = line.Trim().TrimStart('\uFEFF').Split(';');
        return cells.Length >= 2
            && cells[0].Trim().Equals("ФИО", StringComparison.OrdinalIgnoreCase)
            && cells[1].Trim().Equals("Телефон", StringComparison.OrdinalIgnoreCase);
    }
}