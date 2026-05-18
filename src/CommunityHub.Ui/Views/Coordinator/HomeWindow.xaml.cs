using System.Windows;
using CommunityHub.Ui.Views.Coordinator.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class HomeWindow : Window
{
    private readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
    }

    private void StatisticButton_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new StatisticPage(_userId));
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(App.ServiceProvider);
        loginForm.Show();
        this.Close();
    }

    private void RegisterDistrictButton_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new AddDistrictPage(_userId));
    }

    private void RequestsButton_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new RequestManagmentPage(_userId));
    }

    private void MembershipButton_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new DistrictMembershipPage(_userId));
    }

    private void ServicesButton_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new ServicePage(_userId));
    }
}
