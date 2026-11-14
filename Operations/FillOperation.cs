using IoTTelemetryLab.Data;

namespace IoTTelemetryLab.Operations;

public static class FillOperation
{
    private const int ReadingCount = 50;
    private const double MinValue = 0;
    private const double MaxValue = 40;
    private const int MaxNameLength = 100;
    private const int AutoSensorCount = 5;

    public static void Run(AppDbContext context)
    {
        Console.WriteLine("\n=== Наповнення бази телеметрією ===");
        Console.WriteLine("Введіть назву сенсора (порожній рядок - завершити введення).\n");

        while (true)
        {
            Console.Write("Назва сенсора: ");
            var name = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                break;
            }

            if (name.Length > MaxNameLength)
            {
                Console.WriteLine($"  Назва задовга: максимум {MaxNameLength} символів.\n");
                continue;
            }

            if (context.Devices.Any(d => d.Name == name))
            {
                Console.WriteLine($"  Сенсор '{name}' уже є в базі, пропускаємо.\n");
                continue;
            }

            DeviceSeeder.SeedDevice(context, name, ReadingCount, MinValue, MaxValue);
            var savedCount = context.Records.Count(r => r.Device.Name == name);
            Console.WriteLine($"  Сенсор '{name}' створено, додано показів до БД: {savedCount}.\n");
        }

        PrintSummary(context);
    }

    public static void RunAuto(AppDbContext context)
    {
        Console.WriteLine("\n=== Автоматичне наповнення бази ===");

        for (var i = 1; i <= AutoSensorCount; i++)
        {
            var name = $"smoke-{i:D2}";

            if (context.Devices.Any(d => d.Name == name))
            {
                Console.WriteLine($"  '{name}' уже є в базі, пропускаємо.");
                continue;
            }

            DeviceSeeder.SeedDevice(context, name, ReadingCount, MinValue, MaxValue);
            var saved = context.Records.Count(r => r.Device.Name == name);
            Console.WriteLine($"  '{name}': згенеровано {ReadingCount}, збережено {saved}");
        }

        PrintSummary(context);
    }

    private static void PrintSummary(AppDbContext context)
    {
        var devices = context.Devices.OrderBy(d => d.Id).ToList();
        Console.WriteLine($"\nУсього сенсорів у базі: {devices.Count}");

        foreach (var device in devices)
        {
            var recordsCount = context.Records.Count(r => r.DeviceId == device.Id);
            Console.WriteLine($"  Id={device.Id}, Name={device.Name}, показів: {recordsCount}");
        }
    }
}
