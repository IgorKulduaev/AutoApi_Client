using AutoApi_Client.Models;
using AutoApi_Client.Models.Requests;
using AutoApi_Client.Services;
using AutoApi_Client.UI;

namespace AutoApi_Client.Menus;

public static class ModelMenu
{
    private const string Items = """
        1 — список (по страницам)
        2 — все модели
        3 — модель по id (с прейскурантом и поставщиками)
        4 — добавить модель с прейскурантом и поставщиками
        5 — изменить модель
        6 — обновить поставщиков модели
        7 — удалить
        0 — назад
        """;

    public static Task RunAsync(ApiClient api) => MenuLoop.RunAsync("Модели", Items, async choice =>
    {
        switch (choice)
        {
            case "1":
            {
                var page = Input.ReadInt("Страница", 1);
                Table.PrintModels(await api.Models.Get(page));
                return true;
            }
            case "2":
            {
                Table.PrintModels(await api.Models.GetAll());
                return true;
            }
            case "3":
            {
                var id = Input.ReadInt("Id модели");
                var model = await api.Models.GetById(id);
                if (model is null)
                {
                    Console.WriteLine($"Модель {id} не найдена.");
                    return true;
                }

                Table.PrintModelDetails(model);
                return true;
            }
            case "4":
            {
                await CreateWithDetails(api);
                return true;
            }
            case "5":
            {
                await Update(api);
                return true;
            }
            case "6":
            {
                var id = Input.ReadInt("Id модели");
                var model = await api.Models.GetById(id);
                if (model is null)
                {
                    Console.WriteLine($"Модель {id} не найдена.");
                    return true;
                }

                Table.PrintModelDetails(model);
                var producerIds = Input.ReadIds("Id поставщиков");
                await api.Models.UpdateOffers(id, producerIds);
                Console.WriteLine($"Поставщики модели {id} обновлены.");
                return true;
            }
            case "7":
            {
                var id = Input.ReadInt("Id модели");
                var model = await api.Models.GetById(id);
                if (model is null)
                {
                    Console.WriteLine($"Модель {id} не найдена.");
                    return true;
                }

                Table.PrintModelDetails(model);
                if (!Input.ReadBool($"Удалить модель {id}?", false))
                {
                    Console.WriteLine("Удаление отменено.");
                    return true;
                }

                await api.Models.Delete(id);
                Console.WriteLine($"Модель {id} удалена.");
                return true;
            }
            case "0":
                return false;
            default:
                Console.WriteLine("Такого пункта нет.");
                return true;
        }
    });

    private static async Task CreateWithDetails(ApiClient api)
    {
        var model = new Model
        {
            ModelCode = Input.ReadString("Код модели"),
            ModelName = Input.ReadString("Название модели"),
            Color = Input.ReadOptionalString("Цвет") ?? string.Empty,
            Upholstery = Input.ReadOptionalString("Обивка") ?? string.Empty,
            MotorPower = Input.ReadOptionalString("Мощность") ?? string.Empty,
            DoorCount = Input.ReadInt("Число дверей", 4),
            Transmission = Input.ReadOptionalString("КПП") ?? string.Empty
        };

        PriceList? priceList = null;
        if (Input.ReadBool("Добавить прейскурант?", true))
        {
            priceList = new PriceList
            {
                YearOfManufacture = Input.ReadInt("Год выпуска", DateTime.Today.Year),
                Price = Input.ReadDecimal("Цена", 0),
                PrepCost = Input.ReadDecimal("Подготовка", 0),
                TransportCost = Input.ReadDecimal("Транспорт", 0)
            };
        }

        var producerIds = Input.ReadIds("Id поставщиков");

        var request = new ModelCreateRequest
        {
            Model = model,
            PriceList = priceList,
            ProducerIds = producerIds
        };

        var created = await api.Models.CreateWithDetails(request);
        Console.WriteLine($"Модель создана: id {created.ModelId}, \"{created.ModelName}\".");
    }

    private static async Task Update(ApiClient api)
    {
        var id = Input.ReadInt("Id модели");
        var model = await api.Models.GetById(id);
        if (model is null)
        {
            Console.WriteLine($"Модель {id} не найдена.");
            return;
        }

        model.ModelCode = Input.ReadString("Код модели", model.ModelCode);
        model.ModelName = Input.ReadString("Название модели", model.ModelName);
        model.Color = Input.ReadString("Цвет", model.Color);
        model.Upholstery = Input.ReadString("Обивка", model.Upholstery);
        model.MotorPower = Input.ReadString("Мощность", model.MotorPower);
        model.DoorCount = Input.ReadInt("Число дверей", model.DoorCount);
        model.Transmission = Input.ReadString("КПП", model.Transmission);

        await api.Models.Update(model);
        Console.WriteLine($"Модель {id} обновлена.");
    }
}
