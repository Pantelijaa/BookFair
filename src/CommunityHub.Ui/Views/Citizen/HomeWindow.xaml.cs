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

        // ---- Helpers ----
        private void NavigateToDistrictSearch()
        {
            SetActiveNav(btnNavSearch);
            BreadcrumbText.Text = "KvartApp / Pretraga kvartova";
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
            SetActiveNav(btnNavRequests);
            BreadcrumbText.Text = "KvartApp / Moji zahtevi";
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _userId));
        }

        // ---- Browser-style Back / Forward ----
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (ContentFrame.NavigationService.CanGoBack)
                ContentFrame.NavigationService.GoBack();
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (ContentFrame.NavigationService.CanGoForward)
                ContentFrame.NavigationService.GoForward();
        }

        // Postavlja aktivni stil na odabrano nav dugme
        private readonly Button[] _navButtons = Array.Empty<Button>();
        private void SetActiveNav(Button active)
        {
            Button[] allNav = { btnNavSearch, btnNavRequests, btnNavEvents, btnNavMeetings, btnNavTrust };
            foreach (var btn in allNav)
            {
                btn.Style = btn == active
                    ? (Style)FindResource("NavButtonActiveStyle")
                    : (Style)FindResource("NavButtonStyle");
            }
        }
    }
}
