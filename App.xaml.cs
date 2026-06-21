using Microsoft.UI.Xaml;
using NurseryPOS.Services;
using NurseryPOS.ViewModels;
using NurseryPOS.Views;

namespace NurseryPOS;

public partial class App : Application
{
    public static Window Window { get; private set; } = null!;
    public static Microsoft.UI.Dispatching.DispatcherQueue DispatcherQueue { get; private set; } = null!;
    public static nint WindowHandle => WinRT.Interop.WindowNative.GetWindowHandle(Window);

    public App()
    {
        InitializeComponent();
        AppHost.Configure();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Window = new MainWindow();
        DispatcherQueue = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        Window.Activate();
    }

    public static LoginViewModel CreateLoginViewModel() => new(AppHost.GetRequiredService<SupabaseService>());
    public static PosViewModel CreatePosViewModel() => new(AppHost.GetRequiredService<SupabaseService>(), AppHost.GetRequiredService<SessionService>());
    public static ProductsViewModel CreateProductsViewModel() => new(AppHost.GetRequiredService<SupabaseService>());
    public static InventoryViewModel CreateInventoryViewModel() => new(AppHost.GetRequiredService<SupabaseService>());
    public static CustomersViewModel CreateCustomersViewModel() => new(AppHost.GetRequiredService<SupabaseService>());
    public static ReportsViewModel CreateReportsViewModel() => new(AppHost.GetRequiredService<SupabaseService>());
    public static SessionService GetSession() => AppHost.GetRequiredService<SessionService>();
    public static SupabaseService GetSupabase() => AppHost.GetRequiredService<SupabaseService>();
}
