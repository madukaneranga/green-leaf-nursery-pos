namespace NurseryPOS.Models;

public class DailySummary
{
    public int SaleCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal CashTotal { get; set; }
    public decimal CardTotal { get; set; }
}
