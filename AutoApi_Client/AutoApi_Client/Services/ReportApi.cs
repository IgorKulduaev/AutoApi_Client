using System.Net.Http.Json;
using AutoApi_Client.Models.Dto;

namespace AutoApi_Client.Services;

public class ReportApi
{
    private readonly HttpClient client;

    public ReportApi(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<string>> GetNames()
        => await client.GetFromJsonAsync<List<string>>("api/report") ?? new List<string>();

    public async Task<ReportResult?> GetByIndex(int index)
    {
        using var response = await client.GetAsync($"api/report/{index}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ReportResult>();
    }

    public async Task<ReportResult?> GetByName(string name)
    {
        using var response = await client.GetAsync($"api/report/by-name?name={Uri.EscapeDataString(name)}");
        if (ApiResponse.IsNotFound(response)) return null;
        await ApiResponse.EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ReportResult>();
    }
}
