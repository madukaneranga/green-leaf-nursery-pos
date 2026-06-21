using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NurseryPOS.Services;

namespace NurseryPOS.Views;

public static class ReceiptDialog
{
    public static async Task ShowAsync(XamlRoot xamlRoot, string receiptText)
    {
        var receiptPreview = new Border
        {
            Background = new SolidColorBrush(Microsoft.UI.Colors.White),
            BorderBrush = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 210, 210, 210)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(14, 12, 14, 12),
            HorizontalAlignment = HorizontalAlignment.Center,
            MaxWidth = 320,
            Child = new ScrollViewer
            {
                MaxHeight = 440,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new TextBlock
                {
                    Text = receiptText,
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 12,
                    LineHeight = 18,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = new SolidColorBrush(Microsoft.UI.Colors.Black),
                    IsTextSelectionEnabled = true
                }
            }
        };

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = "Receipt",
            PrimaryButtonText = "Print",
            CloseButtonText = "Close",
            DefaultButton = ContentDialogButton.Close,
            Content = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    receiptPreview,
                    new TextBlock
                    {
                        Text = "Enter or Esc — close · Tab to Print",
                        FontSize = 11,
                        Foreground = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 120, 120, 120)),
                        HorizontalAlignment = HorizontalAlignment.Center
                    }
                }
            }
        };

        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;

        try
        {
            ReceiptPrintService.Print(receiptText);
        }
        catch (Exception ex)
        {
            var errorDialog = new ContentDialog
            {
                XamlRoot = xamlRoot,
                Title = "Print failed",
                Content = ex.Message,
                CloseButtonText = "Close"
            };
            await errorDialog.ShowAsync();
        }
    }
}
