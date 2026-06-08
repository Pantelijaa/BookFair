using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Views.Coordinator.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class HomeWindow : Window
{
    private readonly long _userId;
    private int _currentPageIndex = 0;
    private readonly Type[] _pages;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;

        // Define pages in order
        _pages = new[]
        {
            typeof(AddDistrictPage),
            typeof(CityObjects),
            typeof(RequestManagmentPage),
            typeof(StatisticPage),
            typeof(ServicePage)
        };

        this.PreviewKeyDown += HomeWindow_PreviewKeyDown;
        NavBar.SelectedIndex = 0;
    }

    private void HomeWindow_PreviewKeyDown(object sender, KeyEventArgs e)
    {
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

    private void NavigateRelative(int direction)
    {
        if (_pages.Length == 0) return;

        _currentPageIndex = (_currentPageIndex + direction + _pages.Length) % _pages.Length;
        NavBar.SelectedIndex = _currentPageIndex;
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            // Find the parent NavButtonItem
            var parent = button.TemplatedParent as NavButtonItem;
            if (parent != null)
            {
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
    }

}

