namespace AutoApi_Client.Models.Dto;

public class ModelWithPrice
{
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Transmission { get; set; } = string.Empty;
    public int YearOfManufacture { get; set; }
    public decimal TotalCost { get; set; }
}
