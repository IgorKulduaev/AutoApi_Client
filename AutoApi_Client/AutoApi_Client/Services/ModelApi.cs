using System.Net.Http.Json;
using AutoApi_Client.Models;
using AutoApi_Client.Models.Requests;

namespace AutoApi_Client.Services;

public class ModelApi
{
    private readonly HttpClient client;

    public ModelApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<Model>> Get(int? page = null)
    {
        var url = page is null ? "api/model" : $"api/model?page={page}";
        return await client.GetFromJsonAsync<List<Model>>(url) ?? new List<Model>();
    }

    public async Task<List<Model>> GetAll()
        => await client.GetFromJsonAsync<List<Model>>("api/model/all") ?? new List<Model>();

    public async Task<Model?> GetById(int id)
    {
        using var response = await client.GetAsync($"api/model/{id}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Model>();
    }

    public async Task<Model> Create(Model model)
    {
        using var response = await client.PostAsJsonAsync("api/model", model);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Model>() ?? model;
    }

    public async Task<Model> CreateWithDetails(ModelCreateRequest request)
    {
        using var response = await client.PostAsJsonAsync("api/model/with-details", request);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Model>() ?? request.Model;
    }

    public async Task<Model> Update(Model model)
    {
        using var response = await client.PutAsJsonAsync($"api/model/{model.ModelId}", model);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Model>() ?? model;
    }

    public async Task UpdateOffers(int id, IEnumerable<int> producerIds)
    {
        var request = new ModelOffersRequest { ProducerIds = producerIds.Distinct().ToList() };
        using var response = await client.PutAsJsonAsync($"api/model/{id}/offers", request);
        await ApiResponse.EnsureSuccessAsync(response);
    }

    public async Task Delete(int id)
    {
        using var response = await client.DeleteAsync($"api/model/{id}");
        await ApiResponse.EnsureSuccessAsync(response);
    }
}
