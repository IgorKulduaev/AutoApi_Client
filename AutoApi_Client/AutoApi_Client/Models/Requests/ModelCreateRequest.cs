namespace AutoApi_Client.Models.Requests;

public class ModelCreateRequest
{
    public Model Model { get; set; } = new();

    public PriceList? PriceList { get; set; }

    public List<int> ProducerIds { get; set; } = new();
}
