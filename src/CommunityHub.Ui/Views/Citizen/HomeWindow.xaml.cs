using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Views.Citizen.Pages;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Views.Citizen
{
    public partial class HomeWindow : Window
    {
        private readonly long _userId;

        public HomeWindow(long userId)
        {
            InitializeComponent();
            _userId = userId;
            NavigateToDistrictSearch();
        }

        private void SearchDistrictsButton_Click(object sender, RoutedEventArgs e) =>
            NavigateToDistrictSearch();

        private void MyRequestsButton_Click(object sender, RoutedEventArgs e) =>
            NavigateToMyRequests();

        private void EventsButton_Click(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new EventsPage(_userId));

        private void MeetingsButton_Click(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new MeetingsPage(_userId));

        private void TrustRecordButton_Click(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new TrustRecordPage(_userId));

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            new ProfileWindow(_userId).Show();
            this.Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.ServiceProvider.GetRequiredService<LogInForm>().Show();
            this.Close();
        }

        private void NavigateToDistrictSearch()
        {
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new DistrictSearchPage(
                sp.GetRequiredService<IDistrictService>(),
                sp.GetRequiredService<ICitizenService>(),
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICountryService>(),
                _userId));
        }

        private void NavigateToMyRequests()
        {
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _userId));
        }
    }
}