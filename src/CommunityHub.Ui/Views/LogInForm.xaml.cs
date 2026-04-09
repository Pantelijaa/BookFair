using System.Windows;
using CommunityHub.Application.Database.Repositories;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Database.UnitOfWork;

namespace CommunityHub.Ui.Views;

public partial class LogInForm : Window
{
    private readonly UserDbRepository _userRepository;

    public LogInForm()
    {
        InitializeComponent();
        _userRepository = new UserUnitOfWork().UserDbRepository;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string username = UsernameTextBox.Text;
        string password = PasswordBox.Password;

        long? userId = _userRepository.GetIdByCredentials(username, password);
        Role? role = _userRepository.GetRoleById(userId ?? -1);

        if (userId != null)
        {
            switch (role)
            {
                case Role.BuildingManager:
                    MessageBox.Show("Dobrodošli, menadžeru!");
                    Manager.HomeWindow managerHomeWindow = new Manager.HomeWindow(userId.Value);
                    managerHomeWindow.Show();
                    break;
                case Role.Resident:
                    MessageBox.Show("Dobrodošli, stanovniče!");
                    Resident.HomeWindow residentHomeWindow = new Resident.HomeWindow(userId.Value);
                    residentHomeWindow.Show();
                    break;
                case Role.NeighborhoodCoordinator:
                    MessageBox.Show("Dobrodošli, koordinatoru!");
                    Coordinator.HomeWindow coordinatorHomeWindow = new Coordinator.HomeWindow(userId.Value);
                    coordinatorHomeWindow.Show();
                    break;
                case Role.Citizen:
                    MessageBox.Show("Dobrodošli, građanine!");
                    Citizen.HomeWindow citizenHomeWindow = new Citizen.HomeWindow(userId.Value);
                    citizenHomeWindow.Show();
                    break;
                case Role.Servicer:
                    MessageBox.Show("Dobrodošli, serviseru!");
                    Servicer.HomeWindow servicerHomeWindow = new Servicer.HomeWindow(userId.Value);
                    servicerHomeWindow.Show();
                    break;
                default:
                    MessageBox.Show("Dobrodošli!");
                    break;
            }
            this.Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravno korisničko ime ili lozinka.";
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }
    }
}