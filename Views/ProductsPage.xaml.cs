using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.ViewModels;

namespace NurseryPOS.Views;

public sealed partial class ProductsPage : Page
{
    public ProductsViewModel ViewModel { get; }

    public ProductsPage()
    {
        ViewModel = App.CreateProductsViewModel();
        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }
}
