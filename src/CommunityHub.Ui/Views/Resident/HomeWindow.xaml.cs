using System.Windows;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.Views.Resident.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Resident;

public partial class HomeWindow : Window
{
    public readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;

        // Prikazuje pravo ime korisnika iz sesije
        var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();
        UserNameText.Text = session.IsLoggedIn ? session.FullName : "—";

        // Učitaj badge pri otvaranju prozora
        RefreshNotificationBadge();
    }

    /// <summary>
    /// Ažurira badge sa brojem nepročitanih notifikacija.
    /// Poziva se iz NotificationsPage nakon označavanja kao pročitano.
    /// </summary>
    public void RefreshNotificationBadge()
    {
        var notifService = App.ServiceProvider.GetRequiredService<IAdvertisementNotificationService>();
        int count = notifService.GetUnreadCount(_userId);

        if (count > 0)
        {
            NotifBadgeText.Text = count > 99 ? "99+" : count.ToString();
            NotifBadge.Visibility = Visibility.Visible;
        }
        else
        {
            NotifBadge.Visibility = Visibility.Collapsed;
        }
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        navframe.Content = null;
    }

    private void BuildingButton_Click(object sender, RoutedEventArgs e)
    {
        navframe.Navigate(new Uri("/Views/Resident/Pages/BuildingSearchPage.xaml", UriKind.Relative));
    }

    private void RequestButton_Click(object sender, RoutedEventArgs e)
    {
        navframe.Navigate(new Uri("/Views/Resident/Pages/MyRequestsPage.xaml", UriKind.Relative));
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        ProfileWindow profileWindow = new ProfileWindow(_userId);
        profileWindow.Show();
        this.Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = App.ServiceProvider.GetRequiredService<LogInForm>();
        loginForm.Show();
        this.Close();
    }

    private void AdvertisementButton_Click(object sender, RoutedEventArgs e)
        => navframe.Navigate(new AdvertisementBoardPage(_userId));

    private void SharedRoomsButton_Click(object sender, RoutedEventArgs e)
        => navframe.Navigate(new SharedRoomsPage(_userId));

    private void SharedRoomRequestsButton_Click(object sender, RoutedEventArgs e)
        => navframe.Navigate(new MySharedRoomRequestsPage(_userId));

    private void AssembliesButton_Click(object sender, RoutedEventArgs e)
    => navframe.Navigate(new AssembliesPage(_userId));

    private void NotificationsButton_Click(object sender, RoutedEventArgs e)
    {
        navframe.Navigate(new NotificationsPage(_userId));
        // Sakrij badge kad korisnik otvori stranicu (osvježava se unutar NotificationsPage)
        NotifBadge.Visibility = Visibility.Collapsed;
    }

    private void ProblemsButton_Click(object sender, RoutedEventArgs e)
    => navframe.Navigate(new ResidentProblemsPage(_userId));
}