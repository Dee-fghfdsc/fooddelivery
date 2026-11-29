using FoodDelivery.Core.Contracts; // Здесь лежит OrderDto
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Xml.Serialization;

namespace FoodDelivery.Core.Exchange;

public class OrderExportItem
{
    [XmlAttribute("id")]
    public int Id { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Cook { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    // Преобразование из твоего OrderDto
    public static OrderExportItem FromDto(OrderDto r) => new()
    {
        Id = r.Id,
        CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        Client = r.ClientName,
        Phone = r.ClientPhone,
        Address = r.DeliveryAddress,
        Status = r.StatusName,
        Cook = r.CookName ?? "Не назначен",
        Cost = r.TotalCost ?? 0 // Убирает ошибку с decimal? 
    };
}

[XmlRoot("Orders")]
public class OrderExportList
{
    [XmlElement("Order")]
    public List<OrderExportItem> Items { get; set; } = new();
}

public static class OrderExporter
{
    public const string CsvHeader = "Номер;Дата;Клиент;Телефон;Адрес;Статус;Повар;Стоимость";

    public static string ToCsv(IEnumerable<OrderDto> orders)
    {
        var sb = new StringBuilder();
        sb.AppendLine(CsvHeader);

        foreach (var item in orders.Select(OrderExportItem.FromDto))
        {
            sb.Append(item.Id).Append(';')
              .Append(item.CreatedAt).Append(';')
              .Append(Escape(item.Client)).Append(';')
              .Append(item.Phone).Append(';')
              .Append(Escape(item.Address)).Append(';')
              .Append(item.Status).Append(';')
              .Append(Escape(item.Cook)).Append(';')
              .Append(item.Cost.ToString("0.00", CultureInfo.InvariantCulture))
              .AppendLine();
        }
        return sb.ToString();
    }

    public static string ToJson(IEnumerable<OrderDto> orders)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) // Для кириллицы
        };
        return JsonSerializer.Serialize(orders.Select(OrderExportItem.FromDto), options);
    }

    public static string ToXml(IEnumerable<OrderDto> orders)
    {
        var list = new OrderExportList
        {
            Items = orders.Select(OrderExportItem.FromDto).ToList()
        };
        var serializer = new XmlSerializer(typeof(OrderExportList));
        using var writer = new Utf8StringWriter();
        serializer.Serialize(writer, list);
        return writer.ToString();
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}