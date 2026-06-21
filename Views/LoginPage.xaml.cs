using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using NurseryPOS.ViewModels;

namespace NurseryPOS.Views;

public sealed partial class LoginPage : Page
{
    public LoginViewModel ViewModel { get; }

    public LoginPage()
    {
        ViewModel = App.CreateLoginViewModel();
        InitializeComponent();
        ViewModel.LoginSucceeded += OnLoginSucceeded;
    }

    private void PasswordBox_PasswordChanged(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        ViewModel.Password = PasswordBox.Password;
    }

    private void OnLoginSucceeded()
    {
        if (App.Window is MainWindow window)
            window.NavigateToShell();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        ViewModel.LoginSucceeded -= OnLoginSucceeded;
        base.OnNavigatedFrom(e);
    }
}
