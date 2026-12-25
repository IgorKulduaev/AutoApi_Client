using System.Net.Http.Json;
using AutoApi_Client.Models;
using AutoApi_Client.Models.Dto;

namespace AutoApi_Client.Services;

public class OrderApi
{
    private readonly HttpClient client;

    public OrderApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<OrderItem>> Get()
        => await client.GetFromJsonAsync<List<OrderItem>>("api/order") ?? new List<OrderItem>();

    public async Task<List<ModelWithPrice>> GetModelsWithPrice()
        => await client.GetFromJsonAsync<List<ModelWithPrice>>("api/order/models-with-price") ?? new List<ModelWithPrice>();

    public async Task<string> GetNextNumber()
    {
        var result = await client.GetFromJsonAsync<NextOrderNumber>("api/order/next-number");
        return result?.OrderNumber ?? string.Empty;
    }

    public async Task<Order?> GetById(int id)
    {
        using var response = await client.GetAsync($"api/order/{id}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Order>();
    }

    public async Task<Order> Create(Order order)
    {
        using var response = await client.PostAsJsonAsync("api/order", order);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Order>() ?? order;
    }

    public async Task<Order> Update(Order order)
    {
        using var response = await client.PutAsJsonAsync($"api/order/{order.OrderId}", order);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Order>() ?? order;
    }

    public async Task Delete(int id)
    {
        using var response = await client.DeleteAsync($"api/order/{id}");
        await ApiResponse.EnsureSuccessAsync(response);
    }
}
