using System.Net.Http.Json;
using AutoApi_Client.Models;

namespace AutoApi_Client.Services;

public class ClientApi
{
    private readonly HttpClient client;

    public ClientApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<Client>> Get(int? page = null)
    {
        var url = page is null ? "api/client" : $"api/client?page={page}";
        return await client.GetFromJsonAsync<List<Client>>(url) ?? new List<Client>();
    }

    public async Task<List<Client>> GetAll()
        => await client.GetFromJsonAsync<List<Client>>("api/client/all") ?? new List<Client>();

    public async Task<Client?> GetById(int id)
    {
        using var response = await client.GetAsync($"api/client/{id}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Client>();
    }

    public async Task<Client> Create(Client entity)
    {
        using var response = await client.PostAsJsonAsync("api/client", entity);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Client>() ?? entity;
    }

    public async Task<Client> Update(Client entity)
    {
        using var response = await client.PutAsJsonAsync($"api/client/{entity.ClientId}", entity);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Client>() ?? entity;
    }

    public async Task Delete(int id)
    {
        using var response = await client.DeleteAsync($"api/client/{id}");
        await ApiResponse.EnsureSuccessAsync(response);
    }
}
