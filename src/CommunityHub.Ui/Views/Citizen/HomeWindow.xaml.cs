using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Views.Citizen.Pages;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Views.Citizen;

public partial class HomeWindow : Window
{
    private readonly long _userId;

    public HomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;

        // Automatski učitaj DistrictSearchPage pri otvaranju
        NavigateToDistrictSearch();
    }

    private void SearchDistrictsButton_Click(object sender, RoutedEventArgs e)
    {
        NavigateToDistrictSearch();
    }

    private void MyRequestsButton_Click(object sender, RoutedEventArgs e)
    {
        NavigateToMyRequests();
    }

    private void NavigateToDistrictSearch()
    {
        var sp = App.ServiceProvider;
        var searchPage = new DistrictSearchPage(
            sp.GetRequiredService<IDistrictService>(),
            sp.GetRequiredService<ICitizenService>(),
            sp.GetRequiredService<IDistrictAccessRequestService>(),
            sp.GetRequiredService<ICountryService>(),
            _userId);

        ContentFrame.Navigate(searchPage);
    }

    private void NavigateToMyRequests()
    {
        var sp = App.ServiceProvider;
        var requestsPage = new MyRequestsPage(
            sp.GetRequiredService<IDistrictAccessRequestService>(),
            sp.GetRequiredService<ICitizenService>(),
            _userId);

        ContentFrame.Navigate(requestsPage);
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        ProfileWindow profileWindow = new ProfileWindow(_userId);
        profileWindow.Show();
        this.Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(App.ServiceProvider);
        loginForm.Show();
        this.Close();
    }
}