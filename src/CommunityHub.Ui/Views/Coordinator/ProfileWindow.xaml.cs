using System.Windows;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class ProfileWindow : Window
{
    private readonly IUserService _userService;

    private readonly long _userId;
    private User _user;

    public ProfileWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        _userService = ServiceProviderServiceExtensions.GetRequiredService<IUserService>(App.ServiceProvider);
        LoadUser();
    }

    private void LoadUser()
    {
        User? user = _userService.GetById(_userId);
        if (user == null)
        {
            MessageBox.Show("Korisnik nije pronađen.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
            return;
        }

        _user = user;
        UserInfoTextBlock.Text = $"{_user.Name} {_user.Surname} ({_user.BirthDay.ToString("dd.MM.yyyy.")}) {_user.Role.ToString()}";
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        HomeWindow homeWindow = new HomeWindow(_userId);
        homeWindow.Show();
        this.Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(App.ServiceProvider);
        loginForm.Show();
        this.Close();
    }
}

