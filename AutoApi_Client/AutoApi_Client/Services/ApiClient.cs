using System.Net.Http.Headers;

namespace AutoApi_Client.Services;

public sealed class ApiClient : IDisposable
{
    public const string DefaultBaseUrl = "http://localhost:5103";

    public HttpClient Http { get; }

    public string BaseUrl { get; }

    public ProducerApi Producers { get; }

    public ModelApi Models { get; }

    public ClientApi Clients { get; }

    public PriceListApi PriceLists { get; }

    public OrderApi Orders { get; }

    public ReportApi Reports { get; }

    public ApiClient(string baseUrl)
    {
        BaseUrl = baseUrl.TrimEnd('/');
        Http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl + "/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        Http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        Producers = new ProducerApi(Http);
        Models = new ModelApi(Http);
        Clients = new ClientApi(Http);
        PriceLists = new PriceListApi(Http);
        Orders = new OrderApi(Http);
        Reports = new ReportApi(Http);
    }

    public void Dispose() => Http.Dispose();
}
