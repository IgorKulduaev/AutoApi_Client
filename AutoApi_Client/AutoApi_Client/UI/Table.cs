using AutoApi_Client.Models;
using AutoApi_Client.Models.Dto;

namespace AutoApi_Client.UI;

public static class Table
{
    public static void PrintProducers(IEnumerable<Producer> producers)
    {
        Console.WriteLine($"{"Id",-5}{"Код",-10}{"Название",-28}{"Телефон",-22}{"Email",-28}Сайт");
        Console.WriteLine(new string('-', 110));

        foreach (var producer in producers)
        {
            Console.WriteLine(
                $"{producer.ProducerId,-5}{Cut(producer.CompanyCode, 8),-10}{Cut(producer.CompanyName, 26),-28}" +
                $"{Cut(producer.Phone, 20),-22}{Cut(producer.Email, 26),-28}{producer.Website ?? "-"}");
        }
    }

    public static void PrintModels(IEnumerable<Model> models)
    {
        Console.WriteLine($"{"Id",-5}{"Код",-10}{"Модель",-26}{"Цвет",-12}{"КПП",-18}{"Полная стоимость",16}");
        Console.WriteLine(new string('-', 90));

        foreach (var model in models)
        {
            var total = model.PriceList is null
                ? "-"
                : (model.PriceList.Price + model.PriceList.PrepCost + model.PriceList.TransportCost).ToString("N2");
            Console.WriteLine(
                $"{model.ModelId,-5}{Cut(model.ModelCode, 8),-10}{Cut(model.ModelName, 24),-26}" +
                $"{Cut(model.Color, 10),-12}{Cut(model.Transmission, 16),-18}{total,16}");
        }
    }

    public static void PrintModelDetails(Model model)
    {
        Console.WriteLine($"Id:          {model.ModelId}");
        Console.WriteLine($"Код:         {model.ModelCode}");
        Console.WriteLine($"Модель:      {model.ModelName}");
        Console.WriteLine($"Цвет:        {model.Color}");
        Console.WriteLine($"Обивка:      {model.Upholstery}");
        Console.WriteLine($"Мощность:    {model.MotorPower}");
        Console.WriteLine($"Дверей:      {model.DoorCount}");
        Console.WriteLine($"КПП:         {model.Transmission}");

        if (model.PriceList is null)
        {
            Console.WriteLine("Прейскурант: нет");
        }
        else
        {
            var p = model.PriceList;
            Console.WriteLine($"Прейскурант: цена {p.Price:N2}, подготовка {p.PrepCost:N2}, " +
                              $"транспорт {p.TransportCost:N2}, итого {p.Price + p.PrepCost + p.TransportCost:N2}, " +
                              $"год {p.YearOfManufacture}");
        }

        var producers = model.Offers
            .Select(o => o.Producer?.CompanyName ?? $"#{o.ProducerId}")
            .Distinct()
            .ToList();
        Console.WriteLine($"Поставщики:  {(producers.Count == 0 ? "-" : string.Join(", ", producers))}");
    }

    public static void PrintClients(IEnumerable<Client> clients)
    {
        Console.WriteLine($"{"Id",-5}{"Ф.И.О.",-32}{"Телефон",-22}Адрес");
        Console.WriteLine(new string('-', 90));

        foreach (var client in clients)
        {
            Console.WriteLine($"{client.ClientId,-5}{Cut(client.FIO, 30),-32}{Cut(client.Phone, 20),-22}{client.Address}");
        }
    }

    public static void PrintPriceList(IEnumerable<PriceListItem> items)
    {
        Console.WriteLine($"{"Id",-5}{"Модель",-26}{"Год",6}{"Цена",12}{"Подготовка",12}{"Транспорт",12}{"Итого",12}");
        Console.WriteLine(new string('-', 88));

        foreach (var item in items)
        {
            Console.WriteLine(
                $"{item.PriceId,-5}{Cut(item.ModelName, 24),-26}{item.YearOfManufacture,6}" +
                $"{item.Price,12:N2}{item.PrepCost,12:N2}{item.TransportCost,12:N2}{item.TotalCost,12:N2}");
        }
    }

    public static void PrintModelsWithPrice(IEnumerable<ModelWithPrice> items)
    {
        Console.WriteLine($"{"Id",-5}{"Модель",-26}{"Цвет",-12}{"КПП",-18}{"Год",6}{"Итого",14}");
        Console.WriteLine(new string('-', 82));

        foreach (var item in items)
        {
            Console.WriteLine(
                $"{item.ModelId,-5}{Cut(item.ModelName, 24),-26}{Cut(item.Color, 10),-12}" +
                $"{Cut(item.Transmission, 16),-18}{item.YearOfManufacture,6}{item.TotalCost,14:N2}");
        }
    }

    public static void PrintOrders(IEnumerable<OrderItem> items)
    {
        Console.WriteLine($"{"Id",-5}{"Договор",-10}{"Клиент",-26}{"Модель",-24}{"Дата",-12}{"Стоимость",12}");
        Console.WriteLine(new string('-', 92));

        foreach (var item in items)
        {
            Console.WriteLine(
                $"{item.OrderId,-5}{Cut(item.OrderNumber, 8),-10}{Cut(item.ClientFio, 24),-26}" +
                $"{Cut(item.ModelName, 22),-24}{item.OrderDate:dd.MM.yyyy,-12}{item.TotalCost,12:N2}");
        }
    }

    public static void PrintOrderDetails(Order order)
    {
        Console.WriteLine($"Id:        {order.OrderId}");
        Console.WriteLine($"Договор:   {order.OrderNumber}");
        Console.WriteLine($"Дата:      {order.OrderDate:dd.MM.yyyy}");
        Console.WriteLine($"Клиент:    {order.Client?.FIO ?? $"#{order.ClientId}"}");
        Console.WriteLine($"Модель:    {order.Model?.ModelName ?? $"#{order.ModelId}"}");
        Console.WriteLine($"Стоимость: {order.TotalCost:N2}");
    }

    public static void PrintReport(ReportResult report)
    {
        var widths = new int[report.Headers.Count];
        for (var i = 0; i < widths.Length; i++)
        {
            var max = report.Headers[i].Length;
            foreach (var row in report.Rows)
                if (i < row.Count) max = Math.Max(max, row[i].Length);
            widths[i] = Math.Min(max, 32);
        }

        Console.WriteLine(string.Join("  ", report.Headers.Select((h, i) => Cut(h, widths[i]).PadRight(widths[i]))));
        Console.WriteLine(new string('-', widths.Sum() + 2 * (widths.Length - 1)));

        foreach (var row in report.Rows)
        {
            Console.WriteLine(string.Join("  ", row.Select((cell, i) =>
                i < widths.Length ? Cut(cell, widths[i]).PadRight(widths[i]) : cell)));
        }
    }

    private static string Cut(string value, int length)
        => value.Length <= length ? value : value[..(length - 2)] + "..";
}
