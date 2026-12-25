namespace AutoApi_Client.Models;

public class Model
{
    public int ModelId { get; set; }

    public string ModelCode { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string Upholstery { get; set; } = string.Empty;

    public string MotorPower { get; set; } = string.Empty;

    public int DoorCount { get; set; }

    public string Transmission { get; set; } = string.Empty;

    public PriceList? PriceList { get; set; }

    public List<Offer> Offers { get; set; } = new();
}
