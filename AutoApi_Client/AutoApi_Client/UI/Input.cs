using System.Globalization;

namespace AutoApi_Client.UI;

public static class Input
{
    public static string ReadString(string prompt, string? defaultValue = null)
    {
        while (true)
        {
            Console.Write(defaultValue is null ? $"{prompt}: " : $"{prompt} [{defaultValue}]: ");
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            if (!string.IsNullOrWhiteSpace(defaultValue)) return defaultValue;
            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    public static string? ReadOptionalString(string prompt, string? defaultValue = null)
    {
        Console.Write(defaultValue is null ? $"{prompt} (Enter — пропустить): " : $"{prompt} [{defaultValue}]: ");
        var value = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }

    public static int ReadInt(string prompt, int? defaultValue = null)
    {
        while (true)
        {
            Console.Write(defaultValue is null ? $"{prompt}: " : $"{prompt} [{defaultValue}]: ");
            var value = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(value) && defaultValue is not null) return defaultValue.Value;
            if (int.TryParse(value, out var result)) return result;
            Console.WriteLine("Введите целое число.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal? defaultValue = null)
    {
        while (true)
        {
            Console.Write(defaultValue is null ? $"{prompt}: " : $"{prompt} [{defaultValue:N2}]: ");
            var value = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(value) && defaultValue is not null) return defaultValue.Value;
            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result) ||
                decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
                return result;
            Console.WriteLine("Введите число (например, 1500 или 1500,50).");
        }
    }

    public static DateTime ReadDate(string prompt, DateTime? defaultValue = null)
    {
        while (true)
        {
            Console.Write(defaultValue is null
                ? $"{prompt} (дд.мм.гггг): "
                : $"{prompt} [{defaultValue:dd.MM.yyyy}]: ");
            var value = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(value) && defaultValue is not null) return defaultValue.Value;
            if (DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out var result) ||
                DateTime.TryParseExact(value, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
                return result;
            Console.WriteLine("Введите дату в формате дд.мм.гггг.");
        }
    }

    public static bool ReadBool(string prompt, bool defaultValue = false)
    {
        Console.Write($"{prompt} [{(defaultValue ? "д" : "н")}]: ");
        var value = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(value)) return defaultValue;
        return value is "д" or "да" or "y" or "yes" or "1";
    }

    public static List<int> ReadIds(string prompt)
    {
        var text = ReadOptionalString($"{prompt} (через запятую)");
        if (string.IsNullOrWhiteSpace(text)) return new List<int>();

        return text
            .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(part => int.TryParse(part, out var id) ? id : (int?)null)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
    }
}
