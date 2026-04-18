using System.Windows;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Views;

public partial class LogInForm : Window
{
    private readonly IUserService _userService;

    public LogInForm(IUserService userService)
    {
        InitializeComponent();
        _userService = userService;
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
        switch (role)
        {
            case Role.BuildingManager:
                MessageBox.Show("Dobrodošli, menadžeru!");
                new Manager.HomeWindow(userId).Show(); 
                break;
            case Role.Resident:
                MessageBox.Show("Dobrodošli, stanovnice!");
                new Resident.HomeWindow(userId).Show(); 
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
}