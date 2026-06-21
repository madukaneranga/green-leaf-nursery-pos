using System.Drawing;
using System.Drawing.Printing;

namespace NurseryPOS.Services;

public static class ReceiptPrintService
{
    // ~80 mm thermal receipt width at 1/100 inch units.
    private const int ReceiptPaperWidth = 315;

    public static void Print(string receiptText)
    {
        using var document = new PrintDocument
        {
            DocumentName = "POS Receipt"
        };

        document.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);
        document.DefaultPageSettings.Landscape = false;

        try
        {
            document.DefaultPageSettings.PaperSize = new PaperSize("Receipt 80mm", ReceiptPaperWidth, 1100);
        }
        catch
        {
            // Fall back to the printer default if a custom receipt size is unavailable.
        }

        document.PrintPage += (_, e) =>
        {
            if (e.Graphics == null)
                return;

            using var font = new Font("Consolas", 9f);
            var printableWidth = Math.Min(280, e.MarginBounds.Width);
            var layout = new RectangleF(e.MarginBounds.Left, e.MarginBounds.Top, printableWidth, e.MarginBounds.Height);
            e.Graphics.DrawString(receiptText, font, Brushes.Black, layout);
            e.HasMorePages = false;
        };

        document.Print();
    }
}
