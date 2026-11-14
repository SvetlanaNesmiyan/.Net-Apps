using System.Globalization;

namespace IoTTelemetryLab.Operations;

public static class ConsoleInput
{
    public static bool TryReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        var text = Console.ReadLine()?.Trim().Replace(',', '.');

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            Console.WriteLine("  Потрібно ввести число (наприклад, 25.5).");
            return false;
        }

        return true;
    }

    public static bool TryReadDate(string prompt, out DateTime value)
    {
        Console.Write(prompt);
        var text = Console.ReadLine()?.Trim();
        string[] formats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };

        if (!DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
        {
            Console.WriteLine("  Невірний формат дати. Приклад: 2026-11-14 14:30");
            return false;
        }

        return true;
    }
}
