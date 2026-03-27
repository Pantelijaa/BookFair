using System.Windows;
using CommunityHub.Application.Database.Repositories;
using CommunityHub.Application.Domain;

namespace CommunityHub.Ui.Views;

public partial class LogInForm : Window
{
    private readonly UserDbRepository _userRepository;

    public LogInForm()
    {
        InitializeComponent();
        _userRepository = new UserDbRepository();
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
                case Role.Manager:
                    MessageBox.Show("Dobrodošli, menadžeru!");
                    Manager.HomeWindow managerHomeWindow = new Manager.HomeWindow(userId.Value);
                    managerHomeWindow.Show();
                    this.Close();
                    return;
                    break;
                case Role.Resident:
                    MessageBox.Show("Dobrodošli, stanovniče!");
                    break;
                case Role.Coordinator:
                    MessageBox.Show("Dobrodošli, koordinatoru!");
                    break;
                case Role.Citizen:
                    MessageBox.Show("Dobrodošli, građanine!");
                    break;
                case Role.Servicer:
                    MessageBox.Show("Dobrodošli, serviseru!");
                    break;
                default:
                    MessageBox.Show("Dobrodošli!");
                    break;
            }
            HomeWindow homeWindow = new HomeWindow(userId.Value);
            homeWindow.Show();
            this.Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravno korisničko ime ili lozinka.";
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }
    }
}