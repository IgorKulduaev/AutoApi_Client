using System.Net.Http.Json;
using AutoApi_Client.Models;

namespace AutoApi_Client.Services;

public class ProducerApi
{
    private readonly HttpClient client;

    public ProducerApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<Producer>> Get(int? page = null)
    {
        var url = page is null ? "api/producer" : $"api/producer?page={page}";
        return await client.GetFromJsonAsync<List<Producer>>(url) ?? new List<Producer>();
    }

    public async Task<List<Producer>> GetAll()
        => await client.GetFromJsonAsync<List<Producer>>("api/producer/all") ?? new List<Producer>();

    public async Task<Producer?> GetById(int id)
    {
        using var response = await client.GetAsync($"api/producer/{id}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Producer>();
    }

    public async Task<Producer> Create(Producer producer)
    {
        using var response = await client.PostAsJsonAsync("api/producer", producer);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Producer>() ?? producer;
    }

    public async Task<Producer> Update(Producer producer)
    {
        using var response = await client.PutAsJsonAsync($"api/producer/{producer.ProducerId}", producer);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Producer>() ?? producer;
    }

    public async Task Delete(int id)
    {
        using var response = await client.DeleteAsync($"api/producer/{id}");
        await ApiResponse.EnsureSuccessAsync(response);
    }
}
