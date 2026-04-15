using System.Windows;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Servicer;

public partial class HomeWindow : Window
{
    private readonly long _userId;
    private readonly IUserService _userService;
    private readonly IServiceService _serviceService;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        _userService = App.ServiceProvider.GetRequiredService<IUserService>();
        _serviceService = App.ServiceProvider.GetRequiredService<IServiceService>();
        LoadDashboard();
    }

    private void LoadDashboard()
    {
        var user = _userService.GetById(_userId);
        if (user == null)
        {
            MessageBox.Show("Serviser nije pronađen.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
            return;
        }

        WelcomeTextBlock.Text = $"Zdravo {user.Name}!";
        ServicesCountTextBlock.Text = _serviceService.GetByProviderId(_userId).Count.ToString();
        ForumsCountTextBlock.Text = "0";
    }

    private void ServiceRegistrationButton_Click(object sender, RoutedEventArgs e)
    {
        ServiceRegistrationWindow window = new(_userId);
        window.ShowDialog();
        LoadDashboard();
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        ProfileWindow profileWindow = new(_userId);
        profileWindow.Show();
        Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginForm = App.ServiceProvider.GetRequiredService<CommunityHub.Ui.Views.LogInForm>();
        loginForm.Show();
        Close();
    }
}