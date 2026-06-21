using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Models;
using NurseryPOS.Services;
using System.Collections.ObjectModel;

namespace NurseryPOS.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private int _adjustQuantity = 1;

    public int LowStockCount => Products.Count(p => p.IsLowStock && p.StockQuantity > 0);
    public int OutOfStockCount => Products.Count(p => p.StockQuantity == 0);

    public InventoryViewModel(SupabaseService supabase)
    {
        _supabase = supabase;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ClearMessages();
        try
        {
            IsBusy = true;
            var list = await _supabase.GetProductsAsync(activeOnly: false);
            Products = new ObservableCollection<Product>(list.OrderBy(p => p.StockQuantity));
            OnPropertyChanged(nameof(LowStockCount));
            OnPropertyChanged(nameof(OutOfStockCount));
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AdjustStockAsync(string direction)
    {
        if (SelectedProduct == null)
        {
            ErrorMessage = "Select a product from the list first.";
            return;
        }

        ClearMessages();
        try
        {
            IsBusy = true;
            var delta = direction == "add" ? AdjustQuantity : -AdjustQuantity;
            SelectedProduct.StockQuantity = Math.Max(0, SelectedProduct.StockQuantity + delta);
            await _supabase.SaveProductAsync(SelectedProduct);
            StatusMessage = $"Stock updated: {SelectedProduct.Name} = {SelectedProduct.StockQuantity}";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
