using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.Helpers;
using NurseryPOS.Services;

namespace NurseryPOS.Views;

public sealed partial class ShellPage : Page
{
    private readonly SessionService _session;
    private bool _isInitializing;

    public ShellPage()
    {
        _session = App.GetSession();
        InitializeComponent();
        Loaded += ShellPage_Loaded;
    }

    private void ShellPage_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        _isInitializing = true;

        var isAdmin = _session.IsAdmin;
        AdminSeparator.Visibility = isAdmin ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;
        ProductsNav.Visibility = isAdmin ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;
        InventoryNav.Visibility = isAdmin ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;

        UserItem.Content = $"{_session.CurrentUser?.FullName} · {_session.CurrentUser?.Role?.ToUpper()}";
        VersionText.Text = $"v{AppVersion.Number}";

        NavView.SelectedItem = NavView.MenuItems[0];
        ContentFrame.Navigate(typeof(PosPage));

        _isInitializing = false;
    }

    private async void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (_isInitializing || args.SelectedItem is not NavigationViewItem item)
            return;

        var tag = item.Tag?.ToString();
        switch (tag)
        {
            case "pos":
                ContentFrame.Navigate(typeof(PosPage));
                break;
            case "customers":
                ContentFrame.Navigate(typeof(CustomersPage));
                break;
            case "reports":
                ContentFrame.Navigate(typeof(ReportsPage));
                break;
            case "products":
                if (_session.IsAdmin)
                    ContentFrame.Navigate(typeof(ProductsPage));
                break;
            case "inventory":
                if (_session.IsAdmin)
                    ContentFrame.Navigate(typeof(InventoryPage));
                break;
            case "logout":
                _isInitializing = true;
                NavView.SelectedItem = null;
                await App.GetSupabase().SignOutAsync();
                if (App.Window is MainWindow window)
                    window.NavigateToLogin();
                break;
        }
    }
}
