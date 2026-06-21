using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Models;
using NurseryPOS.Services;
using System.Collections.ObjectModel;

namespace NurseryPOS.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;

    [ObservableProperty]
    private ObservableCollection<Customer> _customers = [];

    [ObservableProperty]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _editName = string.Empty;

    [ObservableProperty]
    private string _editPhone = string.Empty;

    [ObservableProperty]
    private string _editEmail = string.Empty;

    [ObservableProperty]
    private string _editNotes = string.Empty;

    public CustomersViewModel(SupabaseService supabase)
    {
        _supabase = supabase;
    }

    public IEnumerable<Customer> FilteredCustomers =>
        string.IsNullOrWhiteSpace(SearchText)
            ? Customers
            : Customers.Where(c =>
                c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (c.Phone?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Email?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

    partial void OnCustomersChanged(ObservableCollection<Customer> value) =>
        OnPropertyChanged(nameof(FilteredCustomers));

    partial void OnSearchTextChanged(string value) =>
        OnPropertyChanged(nameof(FilteredCustomers));

    partial void OnSelectedCustomerChanged(Customer? value)
    {
        if (value == null)
            return;

        EditName = value.Name;
        EditPhone = value.Phone ?? string.Empty;
        EditEmail = value.Email ?? string.Empty;
        EditNotes = value.Notes ?? string.Empty;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ClearMessages();
        try
        {
            IsBusy = true;
            var list = await _supabase.GetCustomersAsync();
            Customers = new ObservableCollection<Customer>(list);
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
    private void NewCustomer()
    {
        ClearMessages();
        SelectedCustomer = null;
        ClearForm();
    }

    private void ClearForm()
    {
        EditName = string.Empty;
        EditPhone = string.Empty;
        EditEmail = string.Empty;
        EditNotes = string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(EditName))
        {
            ErrorMessage = "Customer name is required.";
            return;
        }

        try
        {
            IsBusy = true;
            var customer = SelectedCustomer?.Id != Guid.Empty && SelectedCustomer != null
                ? SelectedCustomer
                : new Customer { Id = Guid.Empty };

            customer.Name = EditName.Trim();
            customer.Phone = string.IsNullOrWhiteSpace(EditPhone) ? null : EditPhone.Trim();
            customer.Email = string.IsNullOrWhiteSpace(EditEmail) ? null : EditEmail.Trim();
            customer.Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim();

            var saved = await _supabase.SaveCustomerAsync(customer);
            StatusMessage = "Customer saved.";
            await LoadAsync();
            SelectedCustomer = Customers.FirstOrDefault(c => c.Id == saved.Id);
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
        if (SelectedCustomer == null)
        {
            ErrorMessage = "Select a customer to delete.";
            return;
        }

        ClearMessages();
        try
        {
            IsBusy = true;
            await _supabase.DeleteCustomerAsync(SelectedCustomer.Id);
            StatusMessage = "Customer deleted.";
            NewCustomer();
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
