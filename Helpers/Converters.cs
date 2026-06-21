using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using NurseryPOS.Models;

namespace NurseryPOS.Helpers;

public class StringNotEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
        => !string.IsNullOrWhiteSpace(value as string) ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
        => value is bool b ? !b : true;

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var invert = parameter?.ToString() == "Invert";
        var visible = value is true;
        if (invert) visible = !visible;
        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class DecimalConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value switch
        {
            decimal d => CurrencyFormatter.Format(d),
            double d => CurrencyFormatter.Format(d),
            float f => CurrencyFormatter.Format(f),
            _ => value?.ToString() ?? string.Empty
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class StockStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is Product product)
        {
            if (product.StockQuantity == 0) return "Out of stock";
            if (product.IsLowStock) return $"Low stock · {product.StockQuantity} left";
            return $"{product.StockQuantity} in stock";
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class StockBadgeBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is Product product)
        {
            if (product.StockQuantity == 0)
                return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 253, 236, 236));
            if (product.IsLowStock)
                return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 255, 244, 229));
        }
        return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 232, 245, 238));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class DateTimeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DateTimeOffset dto)
            return dto.LocalDateTime.ToString("MMM d, h:mm tt");
        if (value is DateTime dt)
            return dt.ToString("MMM d, h:mm tt");
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var invert = parameter?.ToString() == "Invert";
        var hasItems = value is int count && count > 0;
        if (invert) hasItems = !hasItems;
        return hasItems ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

public class StockBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is Product product)
        {
            if (product.StockQuantity == 0)
                return new SolidColorBrush(Microsoft.UI.Colors.IndianRed);
            if (product.IsLowStock)
                return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 180, 120, 0));
        }

        return new SolidColorBrush(Microsoft.UI.Colors.ForestGreen);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}
