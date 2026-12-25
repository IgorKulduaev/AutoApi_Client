using AutoApi_Client.Models;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class PriceListMenu
{
    private const string Items = """
        1 — прейскурант (с полной стоимостью)
        2 — запись по id
        3 — добавить
        4 — изменить
        5 — удалить
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Прейскурант", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                Table.PrintPriceList(await api.PriceLists.Get());
                return true;
            }
            case "2":
            {
                var id = Input.ReadInt("Id записи");
                var priceList = await api.PriceLists.GetById(id);
                if (priceList is null)
                {
                    Console.WriteLine($"Запись {id} не найдена.");
                    return true;
                }

                Console.WriteLine($"Id:          {priceList.PriceId}");
                Console.WriteLine($"Модель:      {priceList.Model?.ModelName ?? $"#{priceList.ModelId}"}");
                Console.WriteLine($"Год:         {priceList.YearOfManufacture}");
                Console.WriteLine($"Цена:        {priceList.Price:N2}");
                Console.WriteLine($"Подготовка:  {priceList.PrepCost:N2}");
                Console.WriteLine($"Транспорт:   {priceList.TransportCost:N2}");
                Console.WriteLine($"Итого:       {priceList.Price + priceList.PrepCost + priceList.TransportCost:N2}");
                return true;
            }
            case "3":
            {
                var priceList = new PriceList
                {
                    ModelId = Input.ReadInt("Id модели"),
                    YearOfManufacture = Input.ReadInt("Год выпуска", DateTime.Today.Year),
                    Price = Input.ReadDecimal("Цена", 0),
                    PrepCost = Input.ReadDecimal("Подготовка", 0),
                    TransportCost = Input.ReadDecimal("Транспорт", 0)
                };
                var created = await api.PriceLists.Create(priceList);
                Console.WriteLine($"Прейскурант добавлен: id {created.PriceId}.");
                return true;
            }
            case "4":
            {
                var id = Input.ReadInt("Id записи");
                var priceList = await api.PriceLists.GetById(id);
                if (priceList is null)
                {
                    Console.WriteLine($"Запись {id} не найдена.");
                    return true;
                }

                priceList.YearOfManufacture = Input.ReadInt("Год выпуска", priceList.YearOfManufacture);
                priceList.Price = Input.ReadDecimal("Цена", priceList.Price);
                priceList.PrepCost = Input.ReadDecimal("Подготовка", priceList.PrepCost);
                priceList.TransportCost = Input.ReadDecimal("Транспорт", priceList.TransportCost);

                await api.PriceLists.Update(priceList);
                Console.WriteLine($"Прейскурант {id} обновлён.");
                return true;
            }
            case "5":
            {
                var id = Input.ReadInt("Id записи");
                var priceList = await api.PriceLists.GetById(id);
                if (priceList is null)
                {
                    Console.WriteLine($"Запись {id} не найдена.");
                    return true;
                }

                if (!Input.ReadBool($"Удалить прейскурант модели {priceList.ModelId}?", false))
                {
                    Console.WriteLine("Удаление отменено.");
                    return true;
                }

                await api.PriceLists.Delete(id);
                Console.WriteLine($"Запись {id} удалена.");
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
