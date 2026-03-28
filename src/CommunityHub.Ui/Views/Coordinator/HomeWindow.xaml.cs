using System.Windows;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class HomeWindow : Window
{
    private readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        ProfileWindow profileWindow = new ProfileWindow(_userId);
        profileWindow.Show();
        this.Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        this.Close();
    }

    private void CountryButton_Click(object sender, RoutedEventArgs e)
    {
        CountryWindow countryWindow = new CountryWindow();
        countryWindow.Show();
        this.Close();
    }
}
