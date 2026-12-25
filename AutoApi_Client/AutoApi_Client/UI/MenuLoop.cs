using AutoApi_Client.Services;

namespace AutoApi_Client.UI;

public static class MenuLoop
{
    public static async Task RunAsync(string title, string items, Func<string, Task<bool>> handler)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");
            Console.WriteLine(items);
            var choice = Input.ReadString("Пункт", "0");
            Console.WriteLine();

            try
            {
                if (!await handler(choice)) return;
            }
            catch (ApiException ex)
            {
                Console.WriteLine($"Ошибка API: {ex.Message}");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Не удалось подключиться к API: {ex.Message}");
                Console.WriteLine("Проверьте, что сервер запущен и адрес указан верно.");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Превышено время ожидания ответа API.");
            }
        }
    }
}
