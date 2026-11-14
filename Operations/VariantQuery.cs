using IoTTelemetryLab.Data;

namespace IoTTelemetryLab.Operations;

public static class VariantQuery
{
    private const double Threshold = 20;

    public static void Run(AppDbContext context)
    {
        var rooms = context.Records
            .Where(r => r.Value > Threshold)
            .Select(r => r.Room)
            .Distinct()
            .OrderBy(room => room)
            .ToList();

        Console.WriteLine($"\n=== Приміщення, де задимленість перевищувала {Threshold}% ===");

        if (rooms.Count == 0)
        {
            Console.WriteLine("  Немає даних: покази вище порога не знайдено.");
            return;
        }

        for (var i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];
            Console.WriteLine($"  {i + 1,2}. {room}");
        }

        Console.WriteLine($"\nУсього приміщень: {rooms.Count}");
    }
}
