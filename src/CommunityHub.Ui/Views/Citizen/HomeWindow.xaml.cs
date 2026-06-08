using System.Windows;
using System.Windows.Controls;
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

        // ---- Navigacija ----
        private void SearchDistrictsButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavSearch);
            BreadcrumbText.Text = "KvartApp / Pretraga kvartova";
            NavigateToDistrictSearch();
        }

        private void MyRequestsButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavRequests);
            BreadcrumbText.Text = "KvartApp / Moji zahtevi";
            NavigateToMyRequests();
        }

        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavEvents);
            BreadcrumbText.Text = "KvartApp / Događaji";
            ContentFrame.Navigate(new EventsPage(_userId));
        }

        private void CityObjectsButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavCityObjects);
            BreadcrumbText.Text = "KvartApp / Gradski objekti";
            ContentFrame.Navigate(new CityObjectsPage(_userId));
        }

        private void MeetingsButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavMeetings);
            BreadcrumbText.Text = "KvartApp / Sastanci";
            ContentFrame.Navigate(new MeetingsPage(_userId));
        }

        private void TrustRecordButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavTrust);
            BreadcrumbText.Text = "KvartApp / Evidencija poverenja";
            ContentFrame.Navigate(new TrustRecordPage(_userId));
        }

        private void CoordinatorReviewButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavReviews);
            BreadcrumbText.Text = "KvartApp / Ocenjivanje koordinatora";
            ContentFrame.Navigate(new CoordinatorReviewPage(_userId));
        }

        private void DonationButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(btnNavDonations);
            BreadcrumbText.Text = "KvartApp / Donacije";
            ContentFrame.Navigate(new DonationPage(_userId));
        }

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

        // ---- Ostale metode ----
        private void SetActiveNav(Button button)
        {
            foreach (var btn in new[] { btnNavSearch, btnNavRequests, btnNavEvents, btnNavCityObjects, btnNavMeetings, btnNavTrust, btnNavReviews, btnNavDonations })
                btn.Background = btn == button ? System.Windows.Media.Brushes.SteelBlue : null;
        }

        private void NavigateToDistrictSearch()
        {
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new DistrictSearchPage(
                sp.GetRequiredService<IDistrictService>(),
                sp.GetRequiredService<ICitizenService>(),
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICountryService>(),
                _userId
            ));
        }

        private void NavigateToMyRequests()
        {
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _userId
            ));
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => ContentFrame.GoBack();
        private void BtnForward_Click(object sender, RoutedEventArgs e) => ContentFrame.GoForward();

    }
}