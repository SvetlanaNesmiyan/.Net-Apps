using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

const string DemoRoom = "Кухня";
const string EmptyRoom = "Балкон";

var builder = Host.CreateApplicationBuilder(args);

var csb = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Не знайдено ConnectionStrings:Default в appsettings.json"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog,
           new[] { DbLoggerCategory.Database.Command.Name },
           LogLevel.Information));

builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();

builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));

using var host = builder.Build();

using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

await services.GetRequiredService<AppDbContext>().Database.MigrateAsync();

var repository = services.GetRequiredService<ITelemetryRepository>();
var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;

if ((await repository.GetAllDevicesAsync()).Count == 0)
{
    foreach (var name in new[] { "smoke-01", "smoke-02", "smoke-03" })
    {
        var saved = await DeviceSeeder.SeedAsync(
            repository, name, settings.ReadingCount, settings.MinValue, settings.MaxValue);
        Console.WriteLine($"Створено '{name}'. Згенеровано: {settings.ReadingCount}, збережено: {saved}");
    }
}

Console.WriteLine("\n--- N+1 ---");
SqlCommandCounter.Reset();
var devices = await repository.GetAllDevicesAsync();
foreach (var d in devices)
{
    var count = await repository.CountRecordsAsync(d.Id);
    Console.WriteLine($"  {d.Name}: {count}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

Console.WriteLine("\n--- Проєкція ---");
SqlCommandCounter.Reset();
var summaries = await repository.GetSummariesAsync();
foreach (var s in summaries)
{
    Console.WriteLine($"  {s.Name}: {s.RecordsCount}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

Console.WriteLine("\n--- Include ---");
SqlCommandCounter.Reset();
var withRecords = await repository.GetDeviceWithRecordsAsync(summaries[0].Id);
Console.WriteLine($"  '{withRecords?.Name}': показів {withRecords?.Records.Count}, SQL-команд: {SqlCommandCounter.Count}");

Console.WriteLine("\n--- CRUD ---");
var temp = await repository.AddDeviceAsync("temp-sensor");
await repository.RenameDeviceAsync(temp.Id, "temp-sensor-renamed");
Console.WriteLine($"  Видалено: {await repository.DeleteDeviceAsync(temp.Id)}");

Console.WriteLine($"\n--- Завдання А: приміщення з показом вище {settings.RoomThreshold} % ---");
var rooms = await repository.GetRoomsAboveThresholdAsync(settings.RoomThreshold);
if (rooms.Count == 0)
{
    Console.WriteLine("  Немає даних.");
}
else
{
    for (var i = 0; i < rooms.Count; i++)
    {
        Console.WriteLine($"  {i + 1,2}. {rooms[i]}");
    }
}

Console.WriteLine($"\n--- Завдання Б: пристрій з показами приміщення '{DemoRoom}' за останню добу ---");
SqlCommandCounter.Reset();
var filtered = await repository.GetDeviceWithRoomRecordsAsync(summaries[0].Id, DemoRoom);
var filteredCommands = SqlCommandCounter.Count;
if (filtered is null)
{
    Console.WriteLine("  Пристрій не знайдено.");
}
else
{
    Console.WriteLine($"  '{filtered.Name}': показів {filtered.Records.Count}, SQL-команд: {filteredCommands}");
    foreach (var r in filtered.Records.OrderBy(x => x.Timestamp).Take(5))
    {
        Console.WriteLine($"    {r.Timestamp:yyyy-MM-dd HH:mm:ss}  {r.Room,-8} {r.Value,6:F2}");
    }
}

Console.WriteLine($"\n--- Завдання Б: порожня вибірка (приміщення '{EmptyRoom}') ---");
var empty = await repository.GetDeviceWithRoomRecordsAsync(summaries[0].Id, EmptyRoom);
if (empty is null || empty.Records.Count == 0)
{
    Console.WriteLine("  Немає даних.");
}
