using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    private readonly INavigationService _navigationService;
    private readonly ISwipeGestureService _swipeGestureService;
    private readonly IPopupService _popupService;


    public HomeWindow(INavigationService navigationService, ISwipeGestureService swipeGestureService, IPopupService popupService)
    {
        InitializeComponent();
        _navigationService = navigationService;
        _swipeGestureService = swipeGestureService;
        _popupService = popupService;

        _navigationService.SetFrame(navframe);
        _swipeGestureService.AttachToFrame(navframe, NavigateRelative);
        ToastHostControl.AttachTo(_popupService);
        BottomBar.SelectedIndex = 0;
        navframe.Navigated += NavFrame_Navigated;
    }


    private void NavigateRelative(int direction)
    {
        if (BottomBar.SelectedIndex == -1) return;

        int totalItems = BottomBar.Items.Count;
        if (totalItems == 0) return;
    
        int currentIndex = BottomBar.SelectedIndex;

        int newIndex = (currentIndex + direction + totalItems) % totalItems;

        BottomBar.SelectedIndex = newIndex;
    }

    private void NavFrame_Navigated(object sender, NavigationEventArgs e)
    {
        if (e.Content == null) return;

        Type currentLoadedPageType = e.Content.GetType();

        BottomBar.SelectionChanged -= BottomBar_SelectionChanged;
        MatchBottomBar(currentLoadedPageType);
        BottomBar.SelectionChanged += BottomBar_SelectionChanged;
    }

    private void MatchBottomBar(Type currentLoadedPageType)
    {
        bool foundMatch = false;
        foreach (var item in BottomBar.Items)
        {
            if (item is NavButton navButton && navButton.TargetPageType == currentLoadedPageType)
            {
                BottomBar.SelectedItem = item;
                foundMatch = true;
                break;
            }
        }
        if (!foundMatch)
        {
            BottomBar.SelectedIndex = -1;
        }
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
