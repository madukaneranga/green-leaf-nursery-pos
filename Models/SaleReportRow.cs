namespace NurseryPOS.Models;

public class SaleReportRow
{
    public Sale Sale { get; set; } = null!;
    public string? CustomerName { get; set; }
    public string? StaffName { get; set; }
    public int ItemCount { get; set; }
}
