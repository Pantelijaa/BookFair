using System.Windows;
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

        // Početna stranica - PRAZNA (nema navigacije ka BuildingSearchPage)
        // Frame ostaje prazan dok korisnik ne odabere sekciju
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        // Početna – ne navigira nigde, samo čisti frame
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
}
