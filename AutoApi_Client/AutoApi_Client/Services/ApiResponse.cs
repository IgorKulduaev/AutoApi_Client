using System.Net;

namespace AutoApi_Client.Services;

internal static class ApiResponse
{
    private const int MaxBodyLength = 500;

    public static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync();
        if (body.Length > MaxBodyLength) body = body[..MaxBodyLength] + "...";
        throw new ApiException(response.StatusCode, body);
    }

    public static bool IsNotFound(HttpResponseMessage response) => response.StatusCode == HttpStatusCode.NotFound;
}
