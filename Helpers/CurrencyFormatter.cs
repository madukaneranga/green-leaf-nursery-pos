using System.Globalization;

namespace NurseryPOS.Helpers;

public static class CurrencyFormatter
{
    private static readonly CultureInfo LkrCulture = CultureInfo.GetCultureInfo("en-LK");

    public static string Format(decimal amount)
        => amount.ToString("LKR #,##0.00", LkrCulture);

    public static string Format(double amount)
        => Format((decimal)amount);
}
