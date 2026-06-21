using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Services;

namespace NurseryPOS.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    public event Action? LoginSucceeded;

    public LoginViewModel(SupabaseService supabase)
    {
        _supabase = supabase;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Enter email and password.";
            return;
        }

        try
        {
            IsBusy = true;
            await _supabase.InitializeAsync();
            await _supabase.SignInAsync(Email.Trim(), Password);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return;
        }
        finally
        {
            IsBusy = false;
        }

        LoginSucceeded?.Invoke();
    }
}
