using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.ViewModels;

namespace NurseryPOS.Views;

public sealed partial class CustomersPage : Page
{
    public CustomersViewModel ViewModel { get; }

    public CustomersPage()
    {
        ViewModel = App.CreateCustomersViewModel();
        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }
}
