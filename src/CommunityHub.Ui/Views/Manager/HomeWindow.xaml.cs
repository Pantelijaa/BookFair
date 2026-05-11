using CommunityHub.Ui.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    private readonly INavigationService _navigationService;
    private const double SCROLL_SPEED_FACTOR = 0.005;
    private const double SCROLL_MINIMUM_VERTICAL_THRESHOLD = 10;
    private const double SCROLL_MINIMUM_HORIZONTAL_THRESHOLD = 50;
    private Point _dragStartPoint;
    private Point _LastMovePoint;
    private bool _isSwiping;
    private bool _hasDragged;
    private bool _isSyncingBottomBar = false;
    private ScrollViewer? _currentScrollViewer;

    public HomeWindow(INavigationService navigationService)
    {
        InitializeComponent();
        _navigationService = navigationService;
        _navigationService.SetFrame(navframe);
        BottomBar.SelectedIndex = 0;

        navframe.PreviewMouseLeftButtonDown += NavFrame_PreviewMouseLeftButtonDown;
        navframe.PreviewMouseMove += NavFrame_PreviewMouseMove;
        navframe.PreviewMouseLeftButtonUp += NavFrame_PreviewMouseLeftButtonUp;
        navframe.Navigated += NavFrame_Navigated;
    }

    private void NavFrame_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isSwiping = true;
        _hasDragged = false;
        _dragStartPoint = e.GetPosition(this);
        _LastMovePoint = _dragStartPoint;
        _currentScrollViewer = null;

    }

    private void NavFrame_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isSwiping || e.LeftButton != MouseButtonState.Pressed) return;
        
        Point currentPoint = e.GetPosition(this);

        if (Math.Abs(currentPoint.X - _dragStartPoint.X) > SCROLL_MINIMUM_HORIZONTAL_THRESHOLD ||
            Math.Abs(currentPoint.Y - _dragStartPoint.Y) > SCROLL_MINIMUM_VERTICAL_THRESHOLD)
        {
            _hasDragged = true;
        }

        if(_currentScrollViewer == null)
        {
            _currentScrollViewer = FindVisualChild<ScrollViewer>(navframe);
        }

        double deltaY = _LastMovePoint.Y - currentPoint.Y;

        if (Math.Abs(deltaY) > SCROLL_MINIMUM_VERTICAL_THRESHOLD && _currentScrollViewer != null)
        { 
            double amountToSctroll = deltaY * SCROLL_SPEED_FACTOR;
            _currentScrollViewer.ScrollToVerticalOffset(_currentScrollViewer.VerticalOffset + amountToSctroll);
            _dragStartPoint = currentPoint;
        }

    }

    private void NavFrame_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isSwiping) return;
        _isSwiping = false;

        Point endPoint = e.GetPosition(this);

        double deltaX = _dragStartPoint.X - endPoint.X;
        double deltaY = _dragStartPoint.Y - endPoint.Y;

        if (Math.Abs(deltaX) > SCROLL_MINIMUM_HORIZONTAL_THRESHOLD && Math.Abs(deltaX) > Math.Abs(deltaY))
        {
            if (deltaX > 0)
            {
                NavigateRelative(1);
            }
            else
            {
                NavigateRelative(-1);
            }
        }
        if (_hasDragged)
        {
            e.Handled = true;
        }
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

    private void NavFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
    {
        if (e.Content == null) return;

        if (e.Content is DependencyObject content)
        {
            _currentScrollViewer = FindVisualChild<ScrollViewer>(content);
        }

        Type currentLoadedPageType = e.Content.GetType();

        _isSyncingBottomBar = true;
        MatchBottomBar(currentLoadedPageType);
        _isSyncingBottomBar = false;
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

    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T typedChild)
                return typedChild;

            var result = FindVisualChild<T>(child);
            if (result != null)
                return result;
        }
        return null;
    }

    private void BottomBar_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncingBottomBar) return;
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
