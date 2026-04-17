using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    public readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        
        BottomBar.SelectedIndex = 0;
    }

    private void BottomBar_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = BottomBar.SelectedItem as NavButton;
        if (selected != null)
        {
            if (PageTitleTextBlock != null)
            {
                PageTitleTextBlock.Text = selected.Text;
            }
            navframe.Navigate(selected.NavigationLink);
        }
    }
}
