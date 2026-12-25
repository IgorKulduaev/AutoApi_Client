using System.Net;

namespace AutoApi_Client.Services;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public string? ResponseBody { get; }

    public ApiException(HttpStatusCode statusCode, string? responseBody)
        : base(BuildMessage(statusCode, responseBody))
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    private static string BuildMessage(HttpStatusCode statusCode, string? responseBody)
    {
        var status = $"{(int)statusCode} {statusCode}";
        return string.IsNullOrWhiteSpace(responseBody) ? status : $"{status}: {responseBody}";
    }
}
