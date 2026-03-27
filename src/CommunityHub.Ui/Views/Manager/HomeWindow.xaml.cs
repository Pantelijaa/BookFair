using System.Windows;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    private readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        navframe.Navigate(new Uri("/Views/Manager/Pages/ProfilePage.xaml", UriKind.Relative));
    }

    private void sidebar_SelectionChanged(object sender, RoutedEventArgs e)
    {
        var selected = sidebar.SelectedItem as NavButton;

        navframe.Navigate(selected.NavigationLink);
    }
}
