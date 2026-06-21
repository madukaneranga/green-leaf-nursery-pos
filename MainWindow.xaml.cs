using Microsoft.UI.Xaml;
using NurseryPOS.Helpers;
using NurseryPOS.Views;
using Windows.Graphics;

namespace NurseryPOS;

public sealed partial class MainWindow : Window
{
    private const int DefaultWidth = 1280;
    private const int DefaultHeight = 800;
    private const int MinimumWidth = 1024;
    private const int MinimumHeight = 640;

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppTitleBar.Title = AppVersion.WindowTitle;
        Title = AppVersion.WindowTitle;

        AppWindow.SetIcon("Assets/AppIcon.ico");

        AppWindow.Resize(new SizeInt32(DefaultWidth, DefaultHeight));

        if (AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
        {
            presenter.IsResizable = true;
            presenter.PreferredMinimumWidth = MinimumWidth;
            presenter.PreferredMinimumHeight = MinimumHeight;
        }

        RootFrame.Navigate(typeof(LoginPage));
    }

    public void NavigateToShell() => RootFrame.Navigate(typeof(ShellPage));
    public void NavigateToLogin() => RootFrame.Navigate(typeof(LoginPage));
}
