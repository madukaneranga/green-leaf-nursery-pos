using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Models;
using NurseryPOS.Services;
using System.Collections.ObjectModel;

namespace NurseryPOS.ViewModels;

public partial class ProductsViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _editName = string.Empty;

    [ObservableProperty]
    private string _editCategory = "Plants";

    [ObservableProperty]
    private string _editSku = string.Empty;

    [ObservableProperty]
    private string _editPriceText = "0";

    [ObservableProperty]
    private string _editStockText = "0";

    [ObservableProperty]
    private string _editLowStockThresholdText = "5";

    [ObservableProperty]
    private bool _editIsActive = true;

    public ProductsViewModel(SupabaseService supabase)
    {
        _supabase = supabase;
    }

    public IEnumerable<Product> FilteredProducts =>
        string.IsNullOrWhiteSpace(SearchText)
            ? Products
            : Products.Where(p =>
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (p.Sku?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

    partial void OnProductsChanged(ObservableCollection<Product> value) =>
        OnPropertyChanged(nameof(FilteredProducts));

    partial void OnSearchTextChanged(string value) =>
        OnPropertyChanged(nameof(FilteredProducts));

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value == null)
            return;

        EditName = value.Name;
        EditCategory = value.Category;
        EditSku = value.Sku ?? string.Empty;
        EditPriceText = value.Price.ToString("0.##");
        EditStockText = value.StockQuantity.ToString();
        EditLowStockThresholdText = value.LowStockThreshold.ToString();
        EditIsActive = value.IsActive;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ClearMessages();
        try
        {
            IsBusy = true;
            var list = await _supabase.GetProductsAsync(activeOnly: false);
            Products = new ObservableCollection<Product>(list);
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
    private void NewProduct()
    {
        ClearMessages();
        SelectedProduct = null;
        ClearForm();
    }

    private void ClearForm()
    {
        EditName = string.Empty;
        EditCategory = "Plants";
        EditSku = string.Empty;
        EditPriceText = "0";
        EditStockText = "0";
        EditLowStockThresholdText = "5";
        EditIsActive = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(EditName))
        {
            ErrorMessage = "Product name is required.";
            return;
        }

        if (!decimal.TryParse(EditPriceText, out var price) || price < 0)
        {
            ErrorMessage = "Enter a valid price.";
            return;
        }

        if (!int.TryParse(EditStockText, out var stock) || stock < 0)
        {
            ErrorMessage = "Enter a valid stock quantity.";
            return;
        }

        if (!int.TryParse(EditLowStockThresholdText, out var lowStockThreshold) || lowStockThreshold < 0)
        {
            ErrorMessage = "Enter a valid low stock threshold.";
            return;
        }

        try
        {
            IsBusy = true;
            var product = SelectedProduct?.Id != Guid.Empty && SelectedProduct != null
                ? SelectedProduct
                : new Product { Id = Guid.Empty };

            product.Name = EditName.Trim();
            product.Category = string.IsNullOrWhiteSpace(EditCategory) ? "Plants" : EditCategory.Trim();
            product.Sku = string.IsNullOrWhiteSpace(EditSku) ? null : EditSku.Trim();
            product.Price = price;
            product.StockQuantity = stock;
            product.LowStockThreshold = lowStockThreshold;
            product.IsActive = EditIsActive;

            var saved = await _supabase.SaveProductAsync(product);
            StatusMessage = "Product saved.";
            await LoadAsync();
            SelectedProduct = Products.FirstOrDefault(p => p.Id == saved.Id);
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
    private async Task DeleteAsync()
    {
        if (SelectedProduct == null)
        {
            ErrorMessage = "Select a product to delete.";
            return;
        }

        ClearMessages();
        try
        {
            IsBusy = true;
            await _supabase.DeleteProductAsync(SelectedProduct.Id);
            StatusMessage = "Product deleted.";
            NewProduct();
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
