using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Helpers;
using NurseryPOS.Models;
using NurseryPOS.Services;
using System.Collections.ObjectModel;

namespace NurseryPOS.ViewModels;

public partial class PosViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;
    private readonly SessionService _session;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    [ObservableProperty]
    private ObservableCollection<CartLine> _cart = [];

    [ObservableProperty]
    private ObservableCollection<Customer> _customers = [];

    [ObservableProperty]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    private CartLine? _selectedCartLine;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _paymentMethod = "cash";

    [ObservableProperty]
    private string _amountTenderedText = string.Empty;

    [ObservableProperty]
    private string? _lastReceipt;

    public decimal Subtotal => Cart.Sum(c => c.LineTotal);
    public decimal Total => Subtotal;
    public decimal ChangeDue => PaymentMethod == "cash" ? Math.Max(0, GetTenderedAmount() - Total) : 0;
    public bool IsCashPayment => PaymentMethod == "cash";

    public event EventHandler<string>? ReceiptReady;

    private decimal GetTenderedAmount() =>
        decimal.TryParse(AmountTenderedText, out var amount) ? amount : 0m;

    public PosViewModel(SupabaseService supabase, SessionService session)
    {
        _supabase = supabase;
        _session = session;
    }

    partial void OnCartChanged(ObservableCollection<CartLine> value) => RefreshCartState();

    private void NotifyTotals()
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(ChangeDue));
    }
    partial void OnAmountTenderedTextChanged(string value) => OnPropertyChanged(nameof(ChangeDue));
    partial void OnPaymentMethodChanged(string value)
    {
        OnPropertyChanged(nameof(ChangeDue));
        OnPropertyChanged(nameof(IsCashPayment));
    }

    public int CartCount => Cart.Count;
    public bool HasCartItems => Cart.Count > 0;
    public string CartCountLabel => CartCount == 1 ? "1 item" : $"{CartCount} items";
    public int FilteredProductCount => FilteredProducts.Count();

    private void RefreshCartState()
    {
        NotifyTotals();
        OnPropertyChanged(nameof(CartCount));
        OnPropertyChanged(nameof(CartCountLabel));
        OnPropertyChanged(nameof(HasCartItems));
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ClearMessages();
        try
        {
            IsBusy = true;
            var products = await _supabase.GetProductsAsync();
            Products = new ObservableCollection<Product>(products);
            var customers = await _supabase.GetCustomersAsync();
            Customers = new ObservableCollection<Customer>(customers);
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

    public IEnumerable<Product> FilteredProducts =>
        string.IsNullOrWhiteSpace(SearchText)
            ? Products
            : Products.Where(p =>
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (p.Sku?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

    partial void OnSearchTextChanged(string value)
    {
        OnPropertyChanged(nameof(FilteredProducts));
        OnPropertyChanged(nameof(FilteredProductCount));
    }

    [RelayCommand]
    private void AddToCart(Product? product)
    {
        if (product == null || product.StockQuantity <= 0)
            return;

        var existing = Cart.FirstOrDefault(c => c.Product.Id == product.Id);
        if (existing != null)
        {
            if (existing.Quantity >= product.StockQuantity)
            {
                ErrorMessage = $"Only {product.StockQuantity} in stock.";
                return;
            }
            existing.Quantity++;
            SelectedCartLine = existing;
        }
        else
        {
            var line = new CartLine { Product = product, Quantity = 1 };
            Cart.Add(line);
            SelectedCartLine = line;
        }

        ClearMessages();
        RefreshCartState();
    }

    [RelayCommand]
    private void AddFromSearch()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            return;

        var term = SearchText.Trim();

        var bySku = Products.FirstOrDefault(p =>
            p.StockQuantity > 0 &&
            !string.IsNullOrWhiteSpace(p.Sku) &&
            string.Equals(p.Sku, term, StringComparison.OrdinalIgnoreCase));
        if (bySku != null)
        {
            AddToCart(bySku);
            SearchText = string.Empty;
            return;
        }

        var matches = FilteredProducts.Where(p => p.StockQuantity > 0).ToList();
        if (matches.Count == 0)
        {
            ErrorMessage = "No matching product found.";
            return;
        }

        AddToCart(matches[0]);
        SearchText = string.Empty;
    }

    [RelayCommand]
    private void RemoveFromCart(CartLine? line)
    {
        if (line == null) return;
        Cart.Remove(line);
        RefreshCartState();
    }

    [RelayCommand]
    private void Increment(CartLine? line)
    {
        if (line == null) return;
        if (line.Quantity >= line.Product.StockQuantity)
        {
            ErrorMessage = $"Only {line.Product.StockQuantity} in stock.";
            return;
        }
        line.Quantity++;
        RefreshCartState();
    }

    [RelayCommand]
    private void Decrement(CartLine? line)
    {
        if (line == null) return;
        if (line.Quantity <= 1)
            Cart.Remove(line);
        else
            line.Quantity--;
        RefreshCartState();
    }

    [RelayCommand]
    private void ClearCart()
    {
        Cart.Clear();
        AmountTenderedText = string.Empty;
        ClearMessages();
        RefreshCartState();
    }

    [RelayCommand]
    private async Task CompleteSaleAsync()
    {
        ClearMessages();

        if (Cart.Count == 0)
        {
            ErrorMessage = "Add items to the cart first.";
            return;
        }

        if (PaymentMethod == "cash" && GetTenderedAmount() < Total)
        {
            ErrorMessage = "Amount tendered is less than total.";
            return;
        }

        try
        {
            IsBusy = true;
            var tendered = GetTenderedAmount();
            var sale = await _supabase.CompleteSaleAsync(
                Cart.ToList(),
                SelectedCustomer,
                PaymentMethod,
                PaymentMethod == "cash" ? tendered : null,
                PaymentMethod == "cash" ? ChangeDue : null);

            var items = Cart.Select(c => new SaleItem
            {
                ProductName = c.Product.Name,
                UnitPrice = c.Product.Price,
                Quantity = c.Quantity,
                LineTotal = c.LineTotal
            }).ToList();

            LastReceipt = ReceiptService.BuildReceipt(sale, items, SelectedCustomer, _session.CurrentUser);
            await ReceiptService.SaveReceiptAsync(LastReceipt, sale);
            ReceiptReady?.Invoke(this, LastReceipt);

            StatusMessage = $"Sale complete — {CurrencyFormatter.Format(sale.Total)}";
            Cart.Clear();
            AmountTenderedText = string.Empty;
            SelectedCustomer = null;
            RefreshCartState();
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
