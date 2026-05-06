using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    private readonly INavigationService _navigationService;

    public HomeWindow(INavigationService navigationService)
    {
        InitializeComponent();
        _navigationService = navigationService;
        _navigationService.SetFrame(navframe);
        BottomBar.SelectedIndex = 0;
    }

    private void BottomBar_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BottomBar.SelectedItem is NavButton selected)
        {
            _navigationService.NavigateTo(selected.TargetPageType);
        }
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(typeof(Pages.SettingsPage));
    }
}
