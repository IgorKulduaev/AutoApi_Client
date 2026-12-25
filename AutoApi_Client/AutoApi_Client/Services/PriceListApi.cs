using System.Net.Http.Json;
using AutoApi_Client.Models;
using AutoApi_Client.Models.Dto;

namespace AutoApi_Client.Services;

public class PriceListApi
{
    private readonly HttpClient client;

    public PriceListApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<PriceListItem>> Get()
        => await client.GetFromJsonAsync<List<PriceListItem>>("api/pricelist") ?? new List<PriceListItem>();

    public async Task<PriceList?> GetById(int id)
    {
        using var response = await client.GetAsync($"api/pricelist/{id}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PriceList>();
    }

    public async Task<PriceList> Create(PriceList priceList)
    {
        using var response = await client.PostAsJsonAsync("api/pricelist", priceList);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PriceList>() ?? priceList;
    }

    public async Task<PriceList> Update(PriceList priceList)
    {
        using var response = await client.PutAsJsonAsync($"api/pricelist/{priceList.PriceId}", priceList);
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PriceList>() ?? priceList;
    }

    public async Task Delete(int id)
    {
        using var response = await client.DeleteAsync($"api/pricelist/{id}");
        await ApiResponse.EnsureSuccessAsync(response);
    }
}
