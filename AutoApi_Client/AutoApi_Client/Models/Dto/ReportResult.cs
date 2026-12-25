namespace AutoApi_Client.Models.Dto;

public class ReportResult
{
    public List<string> Headers { get; set; } = new();

    public List<List<string>> Rows { get; set; } = new();
}
