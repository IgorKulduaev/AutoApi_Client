using AutoApi_Client.Models;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class ProducerMenu
{
    private const string Items = """
        1 — список (по страницам)
        2 — все поставщики
        3 — поставщик по id
        4 — добавить
        5 — изменить
        6 — удалить
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Поставщики", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                var page = Input.ReadInt("Страница", 1);
                Table.PrintProducers(await api.Producers.Get(page));
                return true;
            }
            case "2":
            {
                Table.PrintProducers(await api.Producers.GetAll());
                return true;
            }
            case "3":
            {
                var id = Input.ReadInt("Id поставщика");
                var producer = await api.Producers.GetById(id);
                if (producer is null)
                {
                    Console.WriteLine($"Поставщик {id} не найден.");
                    return true;
                }

                Table.PrintProducers(new[] { producer });
                return true;
            }
            case "4":
            {
                var producer = new Producer
                {
                    CompanyCode = Input.ReadString("Код фирмы"),
                    CompanyName = Input.ReadString("Название"),
                    Phone = Input.ReadOptionalString("Телефон") ?? string.Empty,
                    Email = Input.ReadOptionalString("Email") ?? string.Empty,
                    Website = Input.ReadOptionalString("Сайт")
                };
                var created = await api.Producers.Create(producer);
                Console.WriteLine($"Поставщик создан: id {created.ProducerId}, \"{created.CompanyName}\".");
                return true;
            }
            case "5":
            {
                var id = Input.ReadInt("Id поставщика");
                var producer = await api.Producers.GetById(id);
                if (producer is null)
                {
                    Console.WriteLine($"Поставщик {id} не найден.");
                    return true;
                }

                producer.CompanyCode = Input.ReadString("Код фирмы", producer.CompanyCode);
                producer.CompanyName = Input.ReadString("Название", producer.CompanyName);
                producer.Phone = Input.ReadString("Телефон", producer.Phone);
                producer.Email = Input.ReadString("Email", producer.Email);
                producer.Website = Input.ReadOptionalString("Сайт", producer.Website);

                await api.Producers.Update(producer);
                Console.WriteLine($"Поставщик {id} обновлён.");
                return true;
            }
            case "6":
            {
                var id = Input.ReadInt("Id поставщика");
                var producer = await api.Producers.GetById(id);
                if (producer is null)
                {
                    Console.WriteLine($"Поставщик {id} не найден.");
                    return true;
                }

                Table.PrintProducers(new[] { producer });
                if (!Input.ReadBool($"Удалить поставщика {id}?", false))
                {
                    Console.WriteLine("Удаление отменено.");
                    return true;
                }

                await api.Producers.Delete(id);
                Console.WriteLine($"Поставщик {id} удалён.");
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
