namespace AutoApi_Client.Models.Dto;

public class OrderItem
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ClientFio { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalCost { get; set; }
}
