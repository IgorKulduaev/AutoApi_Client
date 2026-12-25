using System.Globalization;
using System.Text;
using AutoApi_Client.Menus;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

try
{
    Console.OutputEncoding = Encoding.UTF8;
}
catch (IOException)
{
    // Консоль может не поддерживать смену кодировки (например, при перенаправлении вывода).
}

try
{
    var ru = new CultureInfo("ru-RU");
    CultureInfo.DefaultThreadCurrentCulture = ru;
    CultureInfo.DefaultThreadCurrentUICulture = ru;
}
catch (CultureNotFoundException)
{
    // В окружении с invariant globalization остаётся культура по умолчанию.
}

var baseUrl = ResolveBaseUrl(args);

Console.WriteLine("=== AutoApi_Client — клиент AutoSalesApi ===");
Console.WriteLine($"Адрес API: {baseUrl}");
Console.WriteLine("Другой адрес можно передать аргументом: dotnet run --project AutoApi_Client -- http://localhost:7203");
Console.WriteLine();

using var api = new ApiClient(baseUrl);

const string mainItems = """
    1 — Поставщики
    2 — Модели
    3 — Клиенты
    4 — Прейскурант
    5 — Продажи
    6 — Отчёты
    8 — Проверить соединение
    0 — выход
    """;

await MenuLoop.RunAsync("Главное меню", mainItems, async choice =>
{
    switch (choice)
    {
        case "1":
            await ProducerMenu.RunAsync(api);
            return true;
        case "2":
            await ModelMenu.RunAsync(api);
            return true;
        case "3":
            await ClientMenu.RunAsync(api);
            return true;
        case "4":
            await PriceListMenu.RunAsync(api);
            return true;
        case "5":
            await OrderMenu.RunAsync(api);
            return true;
        case "6":
            await ReportMenu.RunAsync(api);
            return true;
        case "8":
            await CheckConnection(api);
            return true;
        case "0":
            return false;
        default:
            Console.WriteLine("Такого пункта нет.");
            return true;
    }
});

Console.WriteLine("До свидания.");

static string ResolveBaseUrl(string[] args)
{
    if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])) return args[0];
    var fromEnv = Environment.GetEnvironmentVariable("AUTOAPI_CLIENT_URL");
    return string.IsNullOrWhiteSpace(fromEnv) ? ApiClient.DefaultBaseUrl : fromEnv;
}

static async Task CheckConnection(ApiClient api)
{
    var producers = await api.Producers.GetAll();
    var models = await api.Models.GetAll();
    var clients = await api.Clients.GetAll();
    Console.WriteLine(
        $"Соединение установлено. Поставщиков: {producers.Count}, моделей: {models.Count}, клиентов: {clients.Count}.");
}
