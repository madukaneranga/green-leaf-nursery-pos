using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.ViewModels;

namespace NurseryPOS.Views;

public sealed partial class InventoryPage : Page
{
    public InventoryViewModel ViewModel { get; }

    public InventoryPage()
    {
        ViewModel = App.CreateInventoryViewModel();
        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }
}
