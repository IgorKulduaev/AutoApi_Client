using AutoApi_Client.Models;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class OrderMenu
{
    private const string Items = """
        1 — продажи (строки с клиентом и моделью)
        2 — продажа по id
        3 — модели с ценой (для оформления)
        4 — следующий номер договора
        5 — оформить продажу
        6 — изменить
        7 — удалить
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Продажи", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                Table.PrintOrders(await api.Orders.Get());
                return true;
            }
            case "2":
            {
                var id = Input.ReadInt("Id продажи");
                var order = await api.Orders.GetById(id);
                if (order is null)
                {
                    Console.WriteLine($"Продажа {id} не найдена.");
                    return true;
                }

                Table.PrintOrderDetails(order);
                return true;
            }
            case "3":
            {
                Table.PrintModelsWithPrice(await api.Orders.GetModelsWithPrice());
                return true;
            }
            case "4":
            {
                Console.WriteLine($"Следующий номер договора: {await api.Orders.GetNextNumber()}");
                return true;
            }
            case "5":
            {
                var nextNumber = await api.Orders.GetNextNumber();
                var order = new Order
                {
                    OrderNumber = Input.ReadString("Номер договора", nextNumber),
                    ClientId = Input.ReadInt("Id клиента"),
                    ModelId = Input.ReadInt("Id модели"),
                    OrderDate = Input.ReadDate("Дата продажи", DateTime.Today),
                    TotalCost = Input.ReadDecimal("Стоимость (0 — рассчитать по прейскуранту)", 0)
                };

                var created = await api.Orders.Create(order);
                Console.WriteLine(
                    $"Продажа оформлена: id {created.OrderId}, договор {created.OrderNumber}, стоимость {created.TotalCost:N2}.");
                return true;
            }
            case "6":
            {
                var id = Input.ReadInt("Id продажи");
                var order = await api.Orders.GetById(id);
                if (order is null)
                {
                    Console.WriteLine($"Продажа {id} не найдена.");
                    return true;
                }

                Table.PrintOrderDetails(order);
                order.OrderNumber = Input.ReadString("Номер договора", order.OrderNumber);
                order.ClientId = Input.ReadInt("Id клиента", order.ClientId);
                order.ModelId = Input.ReadInt("Id модели", order.ModelId);
                order.OrderDate = Input.ReadDate("Дата продажи", order.OrderDate);
                order.TotalCost = Input.ReadDecimal("Стоимость", order.TotalCost);

                await api.Orders.Update(order);
                Console.WriteLine($"Продажа {id} обновлена.");
                return true;
            }
            case "7":
            {
                var id = Input.ReadInt("Id продажи");
                var order = await api.Orders.GetById(id);
                if (order is null)
                {
                    Console.WriteLine($"Продажа {id} не найдена.");
                    return true;
                }

                Table.PrintOrderDetails(order);
                if (!Input.ReadBool($"Удалить продажу {id}?", false))
                {
                    Console.WriteLine("Удаление отменено.");
                    return true;
                }

                await api.Orders.Delete(id);
                Console.WriteLine($"Продажа {id} удалена.");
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
