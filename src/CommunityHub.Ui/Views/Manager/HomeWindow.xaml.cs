using System.Windows;

namespace CommunityHub.Ui.Views.Manager;

public partial class HomeWindow : Window
{
    public readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        navframe.Navigate(new Uri("/Views/Manager/Pages/ProfilePage.xaml", UriKind.Relative));
    }

    private void Sidebar_SelectionChanged(object sender, RoutedEventArgs e)
    {
        var selected = sidebar.SelectedItem as NavButton;
        if (selected != null)
        {
            navframe.Navigate(selected.NavigationLink);
        }
    }
}
