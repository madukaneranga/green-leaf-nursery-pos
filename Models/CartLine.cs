using CommunityToolkit.Mvvm.ComponentModel;

namespace NurseryPOS.Models;

public partial class CartLine : ObservableObject
{
    public Product Product { get; set; } = null!;

    [ObservableProperty]
    private int _quantity;

    public decimal LineTotal => Product.Price * Quantity;

    partial void OnQuantityChanged(int value) => OnPropertyChanged(nameof(LineTotal));
}
