using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.Views.Coordinator.Pages;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class HomeWindow : Window
{
    private readonly long _userId;
    private int _currentPageIndex = 0;
    private readonly Type[] _pages;
    private bool _isDemoActive = false;
    private int _savedPageIndex = 0;
    private System.Threading.CancellationTokenSource _demoCts;
    private System.Threading.Tasks.TaskCompletionSource<bool> _nextStepTcs;
    public static bool IsDemoActive { get; private set; } = false;
    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;

        // Define pages in order
        _pages = new[]
        {
            typeof(HomePage),
            typeof(AddDistrictPage),
            typeof(CityObjects),
            typeof(RequestManagmentPage),
            typeof(StatisticPage),
            typeof(ServicePage),
            typeof(ReviewsPage),
            typeof(BudgetManagmentPage)

        };

        this.PreviewKeyDown += HomeWindow_PreviewKeyDown;
        NavBar.SelectedIndex = 0;
        MainFrame.Navigate(new HomePage(_userId,
        () => SyncNavBarAndNavigate(typeof(RequestManagmentPage)),
        () => SyncNavBarAndNavigate(typeof(StatisticPage)),
        () => SyncNavBarAndNavigate(typeof(BudgetManagmentPage))
    ));
    }

    // 1. Handles the Demo Button click event
    private void DemoButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isDemoActive) StopDemo();
        else StartDemo();
    }

    // NEW: Click event handler for the Next Step button
    private void NextStepButton_Click(object sender, RoutedEventArgs e)
    {
        // Complete the current waiting task to signal the demo loop to move forward
        _nextStepTcs?.TrySetResult(true);
    }

    private void StartDemo()
    {
        if (_isDemoActive) return;

        _isDemoActive = true;
        IsDemoActive = true;
        _savedPageIndex = _currentPageIndex;
        _demoCts = new System.Threading.CancellationTokenSource();

        DemoButton.Content = "Završi demo";
        DemoButton.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E74C3C"));

        // Enable the step button when the demo starts
        NextStepButton.IsEnabled = true;

        _ = RunDemoAsync(_demoCts.Token);
    }

    private void StopDemo()
    {
        if (!_isDemoActive) return;

        _demoCts?.Cancel();
        _demoCts?.Dispose();
        _demoCts = null;

        // Force cancel any pending step clicks so nothing hangs
        _nextStepTcs?.TrySetCanceled();

        _isDemoActive = false;
        IsDemoActive = false;
        DemoButton.Content = "Počni demo";
        DemoButton.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E67E22"));

        // Disable the step button when the demo ends
        NextStepButton.IsEnabled = false;

        _currentPageIndex = _savedPageIndex;
        if (_currentPageIndex >= 0 && _currentPageIndex < NavBar.Items.Count)
        {
            NavBar.SelectedIndex = _currentPageIndex;
        }
    }

    private async Task RunDemoAsync(System.Threading.CancellationToken ct)
    {
        try
        {
            Type[] demoPages = new[]
            {
            typeof(AddDistrictPage),
            typeof(CityObjects),
            typeof(BudgetManagmentPage)
        };

            int demoIdx = 0;

            while (!ct.IsCancellationRequested)
            {
                Type targetPage = demoPages[demoIdx];

                Dispatcher.Invoke(() =>
                {
                    var navItem = NavBar.Items.OfType<NavButtonItem>()
                                        .FirstOrDefault(item => item.TargetPageType == targetPage);
                    if (navItem != null) NavBar.SelectedItem = navItem;
                    else NavigateToPage(targetPage);
                });

                // Wait a moment for page layout loading transitions
                await Task.Delay(500, ct);

                if (MainFrame.Content is IDemoPage demoPage)
                {
                    // Run the specific internal layout animation scripts
                    await demoPage.StartSimulationAsync(ct);
                }

                // --- REPLACED Task.Delay WITH MANUAL BUTTON EVENT AWAIT ---
                // Reset the click signal box for the current step
                _nextStepTcs = new System.Threading.Tasks.TaskCompletionSource<bool>();

                // Create a compound task that wakes up EITHER when clicked, OR when cancelled
                using (ct.Register(() => _nextStepTcs.TrySetCanceled()))
                {
                    // The loop stops here and waits indefinitely until "Next Step" is clicked
                    await _nextStepTcs.Task;
                }
                // ---------------------------------------------------------

                demoIdx = (demoIdx + 1) % demoPages.Length;
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful exit on cancellation
        }
    }

    // 5. Modified PreviewKeyDown to catch the keyboard break command (e.g., ESCAPE)
    private void HomeWindow_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // If the demo is running and the user presses Escape, interrupt it instantly
        if (_isDemoActive && e.Key == Key.Escape)
        {
            StopDemo();
            e.Handled = true;
            return;
        }

        if (e.KeyboardDevice.Modifiers == ModifierKeys.Control)
        {
            if (e.Key == Key.Left)
            {
                NavigateRelative(-1);
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                NavigateRelative(1);
                e.Handled = true;
            }
        }
    }
    private void SyncNavBarAndNavigate(Type targetPageType)
    {
        // Find the button in the NavBar that corresponds to the target page
        var navItem = NavBar.Items.OfType<NavButtonItem>()
                            .FirstOrDefault(item => item.TargetPageType == targetPageType);

        if (navItem != null)
        {
            NavBar.SelectedItem = navItem; // This automatically triggers SelectionChanged
        }
        else
        {
            NavigateToPage(targetPageType); // Fallback if the page isn't in the NavBar
        }
    }
    private void NavigateRelative(int direction)
    {
        if (_pages.Length == 0) return;

        _currentPageIndex = (_currentPageIndex + direction + _pages.Length) % _pages.Length;
        NavBar.SelectedIndex = _currentPageIndex;
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.TemplatedParent is NavButtonItem parent)
        {
            // If the item is already selected, SelectionChanged won't fire.
            // We must force the navigation manually.
            if (NavBar.SelectedItem == parent)
            {
                NavigateToPage(parent.TargetPageType);
            }
            else
            {
                // Otherwise, updating the selected item will trigger NavBar_SelectionChanged
                NavBar.SelectedItem = parent;
            }
        }
    }
    

    private void NavBar_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavBar.SelectedItem is NavButtonItem navButton)
        {
            _currentPageIndex = NavBar.SelectedIndex;
            NavigateToPage(navButton.TargetPageType);
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(App.ServiceProvider);
        loginForm.Show();
        this.Close();
    }

    private void NavigateToPage(Type pageType)
    {
        if (pageType == typeof(StatisticPage))
            MainFrame.Navigate(new StatisticPage(_userId));
        else if (pageType == typeof(AddDistrictPage))
            MainFrame.Navigate(new AddDistrictPage(_userId));
        else if (pageType == typeof(CityObjects))
            MainFrame.Navigate(new CityObjects(_userId));
        else if (pageType == typeof(RequestManagmentPage))
            MainFrame.Navigate(new RequestManagmentPage(_userId));
        else if (pageType == typeof(ServicePage))
            MainFrame.Navigate(new ServicePage(_userId));
        else if (pageType == typeof(ReviewsPage))
            MainFrame.Navigate(new ReviewsPage(_userId));
        else if (pageType == typeof(BudgetManagmentPage))
            MainFrame.Navigate(new BudgetManagmentPage(_userId));
        else if (pageType == typeof(HomePage))
            MainFrame.Navigate(new HomePage(_userId,
                () => SyncNavBarAndNavigate(typeof(RequestManagmentPage)),
                () => SyncNavBarAndNavigate(typeof(StatisticPage)),
                () => SyncNavBarAndNavigate(typeof(BudgetManagmentPage))));

    }

}

