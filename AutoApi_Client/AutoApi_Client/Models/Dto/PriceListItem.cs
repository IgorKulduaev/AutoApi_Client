namespace AutoApi_Client.Models.Dto;

public class PriceListItem
{
    public int PriceId { get; set; }
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public int YearOfManufacture { get; set; }
    public decimal Price { get; set; }
    public decimal PrepCost { get; set; }
    public decimal TransportCost { get; set; }
    public decimal TotalCost { get; set; }
}
