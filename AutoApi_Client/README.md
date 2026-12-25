# AutoApi_Client

Консольный клиент REST API для **AutoSalesApi** (проект `AvtoProject`): поставщики,
модели, клиенты, прейскурант, продажи и отчёты. Показывает работу с HTTP через
`HttpClient` и `System.Net.Http.Json`: GET/POST/PUT/DELETE, типизированные модели,
обработка кодов ответа и понятные сообщения об ошибках.

## Структура

```
AutoApi_Client.slnx
AutoApi_Client/
├── Models/                     # сущности AutoSalesApi
│   ├── Producer.cs, Model.cs, Offer.cs, PriceList.cs, Client.cs, Order.cs
│   ├── Dto/                    # PriceListItem, ModelWithPrice, OrderItem, ReportResult
│   └── Requests/               # ModelCreateRequest, ModelOffersRequest
├── Services/
│   ├── ApiClient.cs            # HttpClient + базовый адрес
│   ├── ProducerApi.cs          # /api/producer
│   ├── ModelApi.cs             # /api/model
│   ├── ClientApi.cs            # /api/client
│   ├── PriceListApi.cs         # /api/pricelist
│   ├── OrderApi.cs             # /api/order
│   ├── ReportApi.cs            # /api/report
│   ├── ApiException.cs         # ошибка API с кодом и телом ответа
│   └── ApiResponse.cs          # проверка успешности ответа
├── Menus/                      # подменю по разделам
├── UI/                         # ввод, таблицы, цикл меню
└── Program.cs                  # главное меню
```

## Требования

- .NET SDK 10.0
- Запущенный **AutoSalesApi** и PostgreSQL (БД `first_db` на `localhost:6432`)

Запуск сервера и БД (из архива `AvtoProject-RestAPI`):

```bash
docker compose up -d
dotnet run --project AutoSalesApi
```

Swagger: http://localhost:5103/swagger

## Запуск клиента

```bash
dotnet run --project AutoApi_Client
```

По умолчанию клиент обращается к `http://localhost:5103`. Другой адрес можно задать
аргументом или переменной окружения:

```bash
dotnet run --project AutoApi_Client -- https://localhost:7203
# или
AUTOAPI_CLIENT_URL=https://localhost:7203 dotnet run --project AutoApi_Client
```

## Возможности меню

| Раздел | Действия | Запросы к API |
|---|---|---|
| Поставщики | список, все, по id, добавить, изменить, удалить | `GET/POST/PUT/DELETE /api/producer` |
| Модели | список, все, по id, создать с прейскурантом и поставщиками, изменить, обновить поставщиков, удалить | `/api/model`, `/api/model/with-details`, `/api/model/{id}/offers` |
| Клиенты | список, все, по id, добавить, изменить, удалить | `GET/POST/PUT/DELETE /api/client` |
| Прейскурант | список с полной стоимостью, по id, добавить, изменить, удалить | `/api/pricelist` |
| Продажи | список строк, по id, модели с ценой, следующий номер, оформить, изменить, удалить | `/api/order`, `/api/order/models-with-price`, `/api/order/next-number` |
| Отчёты | список, по номеру (0..4), по названию | `/api/report`, `/api/report/{index}`, `/api/report/by-name` |

Оформить продажу можно с `Стоимость = 0` — сервер сам посчитает её по прейскуранту модели.

## Пример использования класса

```csharp
using var api = new ApiClient("http://localhost:5103");

List<Producer> producers = await api.Producers.GetAll();
List<Model> models = await api.Models.GetAll();

var order = new Order
{
    OrderNumber = await api.Orders.GetNextNumber(),
    ClientId = 1,
    ModelId = 2,
    OrderDate = DateTime.Today,
    TotalCost = 0
};

var created = await api.Orders.Create(order);
Console.WriteLine($"Оформлено: {created.OrderNumber}, {created.TotalCost:N2}");
```

## Особенности AutoSalesApi

- Валидация: `FIO`, `ModelCode`, `ModelName`, `OrderNumber`, `CompanyCode`, `CompanyName`
  обязательны; год прейскуранта 1950..2100, цена > 0. Ошибки приходят как 400 с телом —
  клиент выводит их в виде `Ошибка API: 400 ...`.
- Удаление клиента или модели, на которые есть заказы, запрещено (FK RESTRICT) —
  сервер вернёт 400 с сообщением.
- GET по id кэшируется на сервере 5 секунд (`[ResponseCache]` + `UseResponseCaching`),
  поэтому сразу после изменения повторное чтение может показать старые данные.
  Подождите ~5 секунд — это поведение сервера, а не клиента.
- Аутентификации в AutoSalesApi нет, поэтому токен не используется.
