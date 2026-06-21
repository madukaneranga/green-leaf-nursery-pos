using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.Models;
using NurseryPOS.ViewModels;
using Windows.System;

namespace NurseryPOS.Views;

public sealed partial class PosPage : Page
{
    public PosViewModel ViewModel { get; }

    public int PaymentIndex
    {
        get => ViewModel.PaymentMethod == "card" ? 1 : 0;
        set => ViewModel.PaymentMethod = value == 1 ? "card" : "cash";
    }

    public PosPage()
    {
        ViewModel = App.CreatePosViewModel();
        InitializeComponent();
        ViewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(ViewModel.PaymentMethod))
                Bindings.Update();
        };
        ViewModel.ReceiptReady += async (_, receipt) =>
        {
            await ReceiptDialog.ShowAsync(XamlRoot, receipt);
            FocusSearch();
        };
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.LoadCommand.ExecuteAsync(null);
        FocusSearch();
    }

    private void FocusSearch()
    {
        SearchBox.Focus(FocusState.Programmatic);
    }

    private void SearchBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            ViewModel.AddFromSearchCommand.Execute(null);
            e.Handled = true;
            FocusSearch();
        }
        else if (e.Key == VirtualKey.Escape)
        {
            ViewModel.SearchText = string.Empty;
            e.Handled = true;
            FocusSearch();
        }
    }

    private void ProductGrid_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is Product product)
            ViewModel.AddToCartCommand.Execute(product);
    }

    private void ProductGrid_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter && ProductGrid.SelectedItem is Product product)
        {
            ViewModel.AddToCartCommand.Execute(product);
            e.Handled = true;
            FocusSearch();
        }
    }

    private void CartList_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        var line = ViewModel.SelectedCartLine;
        if (line == null)
            return;

        switch (e.Key)
        {
            case VirtualKey.Add:
                ViewModel.IncrementCommand.Execute(line);
                e.Handled = true;
                break;
            case VirtualKey.Subtract:
                ViewModel.DecrementCommand.Execute(line);
                e.Handled = true;
                break;
            case VirtualKey.Delete:
                ViewModel.RemoveFromCartCommand.Execute(line);
                e.Handled = true;
                break;
        }
    }

    private void SyncAmountFromUi()
    {
        ViewModel.AmountTenderedText = AmountBox.Text;
    }

    private void CompleteSale()
    {
        SyncAmountFromUi();
        ViewModel.CompleteSaleCommand.Execute(null);
    }

    private void AmountBox_LostFocus(object sender, RoutedEventArgs e) => SyncAmountFromUi();

    private void AmountBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            CompleteSale();
            e.Handled = true;
        }
    }

    private void CompleteSale_Click(object sender, RoutedEventArgs e) => CompleteSale();

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is Product product)
            ViewModel.AddToCartCommand.Execute(product);
    }

    private void Increment_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is CartLine line)
            ViewModel.IncrementCommand.Execute(line);
    }

    private void Decrement_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is CartLine line)
            ViewModel.DecrementCommand.Execute(line);
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is CartLine line)
            ViewModel.RemoveFromCartCommand.Execute(line);
    }

    private void FocusSearch_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        FocusSearch();
    }

    private void CompleteSale_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        CompleteSale();
    }

    private void ClearCart_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.ClearCartCommand.Execute(null);
        FocusSearch();
    }

    private void FocusAmount_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.PaymentMethod = "cash";
        AmountBox.Focus(FocusState.Programmatic);
    }

    private void CashPayment_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.PaymentMethod = "cash";
        AmountBox.Focus(FocusState.Programmatic);
    }

    private void CardPayment_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.PaymentMethod = "card";
        CompleteSaleButton.Focus(FocusState.Programmatic);
    }
}
