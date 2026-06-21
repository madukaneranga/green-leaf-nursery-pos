using NurseryPOS.Models;
using NurseryPOS.Helpers;

namespace NurseryPOS.Services;

public static class ReceiptService
{
    public static string BuildReceipt(
        Sale sale,
        IReadOnlyList<SaleItem> items,
        Customer? customer,
        Profile? staff)
    {
        var lines = new List<string>
        {
            "================================",
            "       GREEN LEAF NURSERY",
            "================================",
            $"Date: {sale.CreatedAt.LocalDateTime:g}",
            $"Receipt: {sale.Id.ToString()[..8].ToUpper()}",
            $"Staff: {staff?.FullName ?? "—"}",
            customer != null ? $"Customer: {customer.Name}" : "Customer: Walk-in",
            "--------------------------------",
        };

        foreach (var item in items)
        {
            lines.Add($"{item.ProductName}");
            lines.Add($"  {item.Quantity} x {CurrencyFormatter.Format(item.UnitPrice)} = {CurrencyFormatter.Format(item.LineTotal)}");
        }

        lines.Add("--------------------------------");
        lines.Add($"Subtotal: {CurrencyFormatter.Format(sale.Subtotal)}");
        if (sale.Tax > 0)
            lines.Add($"Tax:      {CurrencyFormatter.Format(sale.Tax)}");
        lines.Add($"TOTAL:    {CurrencyFormatter.Format(sale.Total)}");
        lines.Add($"Payment:  {sale.PaymentMethod.ToUpper()}");

        if (sale.PaymentMethod == "cash" && sale.AmountTendered.HasValue)
        {
            lines.Add($"Tendered: {CurrencyFormatter.Format(sale.AmountTendered.Value)}");
            lines.Add($"Change:   {CurrencyFormatter.Format(sale.ChangeGiven ?? 0)}");
        }

        lines.Add("================================");
        lines.Add("   Thank you for your purchase!");
        lines.Add("================================");

        return string.Join(Environment.NewLine, lines);
    }

    public static async Task<string> SaveReceiptAsync(string receiptText, Sale sale)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "NurseryPOS",
            "Receipts");

        Directory.CreateDirectory(folder);

        var fileName = $"receipt_{sale.CreatedAt.LocalDateTime:yyyyMMdd_HHmmss}_{sale.Id.ToString()[..8]}.txt";
        var path = Path.Combine(folder, fileName);
        await File.WriteAllTextAsync(path, receiptText);
        return path;
    }
}
