using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NurseryPOS.Models;
using NurseryPOS.Services;
using System.Collections.ObjectModel;

namespace NurseryPOS.ViewModels;

public partial class ReportsViewModel : ViewModelBase
{
    private readonly SupabaseService _supabase;

    [ObservableProperty]
    private DateTimeOffset _reportDate = DateTimeOffset.Now;

    [ObservableProperty]
    private ObservableCollection<SaleReportRow> _sales = [];

    [ObservableProperty]
    private DailySummary _summary = new();

    public ReportsViewModel(SupabaseService supabase)
    {
        _supabase = supabase;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ClearMessages();
        try
        {
            IsBusy = true;
            var sales = await _supabase.GetSalesForDateAsync(ReportDate.Date);
            var saleItems = await _supabase.GetSaleItemsAsync(sales.Select(s => s.Id));
            var customers = await _supabase.GetCustomersAsync();
            var profiles = await _supabase.GetProfilesAsync();

            var rows = sales.Select(sale => new SaleReportRow
            {
                Sale = sale,
                CustomerName = customers.FirstOrDefault(c => c.Id == sale.CustomerId)?.Name,
                StaffName = profiles.FirstOrDefault(p => p.Id == sale.StaffId)?.FullName,
                ItemCount = saleItems.Count(i => i.SaleId == sale.Id)
            }).ToList();

            Sales = new ObservableCollection<SaleReportRow>(rows);

            Summary = new DailySummary
            {
                SaleCount = sales.Count,
                TotalRevenue = sales.Sum(s => s.Total),
                CashTotal = sales.Where(s => s.PaymentMethod == "cash").Sum(s => s.Total),
                CardTotal = sales.Where(s => s.PaymentMethod == "card").Sum(s => s.Total)
            };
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
