using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.Services.Interfaces;
using System.Windows;

namespace CommunityHub.Ui.Views;

public partial class LogInForm : Window
{
    private readonly IWindowService _windowService;
    private readonly IUserService _userService;
    private readonly ICurrentUserSession _currentUserSession;

    public LogInForm(IUserService userService, IWindowService windowService, ICurrentUserSession currentUserSession)
    {
        InitializeComponent();
        _userService = userService;
        _windowService = windowService;
        _currentUserSession = currentUserSession;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        long? userId = _userService.GetIdByCredentials(UsernameTextBox.Text, PasswordBox.Password);

        if (userId != null)
        {
            Role? role = _userService.GetRoleById(userId.Value);
            OpenRoleWindow(role, userId.Value);
            this.Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravno korisničko ime ili lozinka.";
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }
    }

    private void OpenRoleWindow(Role? role, long userId)
    {
        var userDto = _userService.GetById(userId);
        string fullName = userDto != null ? $"{userDto.Name} {userDto.Surname}" : "Unknown User";
        _currentUserSession.Login(userId, fullName);

        switch (role)
        {
            case Role.BuildingManager:
                MessageBox.Show("Dobrodošli, menadžeru!");
                OpenManagerWindow(userId); 
                break;
            case Role.Resident:
                MessageBox.Show("Dobrodošli, stanovnice!");
                new Resident.HomeWindow(userId).Show();
                this.Close();
                break;
            case Role.NeighborhoodCoordinator:
                MessageBox.Show("Dobrodošli, koordinatoru!");
                new Coordinator.HomeWindow(userId).Show(); 
                break;
            case Role.Citizen:
                MessageBox.Show("Dobrodošli, građanine!");
                new Citizen.HomeWindow(userId).Show(); 
                break;
            case Role.Servicer:
                MessageBox.Show("Dobrodošli, serviseru!");
                new Servicer.HomeWindow(userId).Show(); 
                break;
            default:
                break;
        }
    }

    private void OpenManagerWindow(long userId)
    {
        var userDto = _userService.GetById(userId);
        string fullName = userDto != null ? $"{userDto.Name} {userDto.Surname}" : "Unknown User";

        _currentUserSession.Login(userId, fullName);
        _windowService.ShowWindow<Manager.HomeWindow>();
        _windowService.CloseWindow(App.Current.MainWindow);
    }
}