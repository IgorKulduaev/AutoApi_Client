using AutoApi_Client.Models;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class ClientMenu
{
    private const string Items = """
        1 — список (по страницам)
        2 — все клиенты
        3 — клиент по id
        4 — добавить
        5 — изменить
        6 — удалить
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Клиенты", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                var page = Input.ReadInt("Страница", 1);
                Table.PrintClients(await api.Clients.Get(page));
                return true;
            }
            case "2":
            {
                Table.PrintClients(await api.Clients.GetAll());
                return true;
            }
            case "3":
            {
                var id = Input.ReadInt("Id клиента");
                var client = await api.Clients.GetById(id);
                if (client is null)
                {
                    Console.WriteLine($"Клиент {id} не найден.");
                    return true;
                }

                Table.PrintClients(new[] { client });
                return true;
            }
            case "4":
            {
                var client = new Client
                {
                    FIO = Input.ReadString("Ф.И.О."),
                    Phone = Input.ReadOptionalString("Телефон") ?? string.Empty,
                    Address = Input.ReadOptionalString("Адрес") ?? string.Empty
                };
                var created = await api.Clients.Create(client);
                Console.WriteLine($"Клиент создан: id {created.ClientId}, {created.FIO}.");
                return true;
            }
            case "5":
            {
                var id = Input.ReadInt("Id клиента");
                var client = await api.Clients.GetById(id);
                if (client is null)
                {
                    Console.WriteLine($"Клиент {id} не найден.");
                    return true;
                }

                client.FIO = Input.ReadString("Ф.И.О.", client.FIO);
                client.Phone = Input.ReadString("Телефон", client.Phone);
                client.Address = Input.ReadString("Адрес", client.Address);

                await api.Clients.Update(client);
                Console.WriteLine($"Клиент {id} обновлён.");
                return true;
            }
            case "6":
            {
                var id = Input.ReadInt("Id клиента");
                var client = await api.Clients.GetById(id);
                if (client is null)
                {
                    Console.WriteLine($"Клиент {id} не найден.");
                    return true;
                }

                Table.PrintClients(new[] { client });
                if (!Input.ReadBool($"Удалить клиента {id}?", false))
                {
                    Console.WriteLine("Удаление отменено.");
                    return true;
                }

                await api.Clients.Delete(id);
                Console.WriteLine($"Клиент {id} удалён.");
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
