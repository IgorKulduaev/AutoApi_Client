using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class ReportMenu
{
    private const string Items = """
        1 — список отчётов
        2 — отчёт по номеру
        3 — отчёт по названию
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Отчёты", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                var names = await api.Reports.GetNames();
                for (var i = 0; i < names.Count; i++)
                    Console.WriteLine($"{i}. {names[i]}");
                return true;
            }
            case "2":
            {
                var index = Input.ReadInt("Номер отчёта");
                var report = await api.Reports.GetByIndex(index);
                if (report is null)
                {
                    Console.WriteLine($"Отчёт {index} не найден.");
                    return true;
                }

                Table.PrintReport(report);
                return true;
            }
            case "3":
            {
                var name = Input.ReadString("Название отчёта");
                var report = await api.Reports.GetByName(name);
                if (report is null)
                {
                    Console.WriteLine($"Отчёт \"{name}\" не найден.");
                    return true;
                }

                Table.PrintReport(report);
                return true;
            }
            case "0":
                return false;
            default:
                Console.WriteLine("Такого пункта нет.");
                return true;
        }
    });
}
