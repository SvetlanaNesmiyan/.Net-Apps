using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Operations;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

using var context = new AppDbContext();

while (true)
{
    Console.WriteLine("\n=== IoTTelemetryLab: головне меню ===");
    Console.WriteLine("  1 - Наповнити базу вручну (Create)");
    Console.WriteLine("  2 - Автонаповнення: 5 сенсорів задимленості (Create)");
    Console.WriteLine("  3 - Переглянути сенсори та покази (Read)");
    Console.WriteLine("  4 - Перейменувати сенсор (Update)");
    Console.WriteLine("  5 - Видалити сенсор з показами (Delete, каскад)");
    Console.WriteLine("  6 - Видалити покази за умовою (Delete)");
    Console.WriteLine("  7 - Індивідуальний запит: приміщення з задимленістю > 20 %");
    Console.WriteLine("  0 - Вихід");
    Console.Write("Оберіть пункт: ");

    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1": FillOperation.Run(context); break;
        case "2": FillOperation.RunAuto(context); break;
        case "3": ReadOperation.Run(context); break;
        case "4": UpdateOperation.Run(context); break;
        case "5": DeleteDeviceOperation.Run(context); break;
        case "6": DeleteRecordsOperation.Run(context); break;
        case "7": VariantQuery.Run(context); break;
        case "0": return;
        default: Console.WriteLine("  Невідомий пункт меню."); break;
    }
}
