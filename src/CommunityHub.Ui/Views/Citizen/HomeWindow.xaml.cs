using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Views.Citizen.Pages;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Views.Citizen
{
    public partial class HomeWindow : Window
    {
        private readonly long _userId;
        private readonly ITooltipHelpService _tooltipHelpService;

        // Redosled stranica za kružnu ◀ ▶ navigaciju (Profil nije uključen).
        private int _currentPageIndex = 0;
        private Action[] _pageOrder = Array.Empty<Action>();

        public HomeWindow(long userId)
        {
            InitializeComponent();
            _userId = userId;
            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();

            _pageOrder = new Action[]
            {
                GoToDistrictSearch,
                GoToMyRequests,
                GoToEvents,
                GoToCityObjects,
                GoToMeetings,
                GoToTrustRecord,
                GoToCoordinatorReview,
                GoToDonations
            };

            _currentPageIndex = 0;
            _pageOrder[_currentPageIndex]();

            UpdateTooltipToggleUI();

            Loaded += HomeWindow_Loaded;
            Closed += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipToggleUI();

        private void UpdateTooltipToggleUI()
        {
            if (_tooltipHelpService.IsEnabled)
            {
                txtTooltipStatus.Text = "Uključena";
                btnToggleTooltips.Content = "Isključi tooltipe";
            }
            else
            {
                txtTooltipStatus.Text = "Isključena";
                btnToggleTooltips.Content = "Uključi tooltipe";
            }
        }

        private void ToggleTooltips_Click(object sender, RoutedEventArgs e)
        {
            _tooltipHelpService.Toggle();
        }

        private void HomeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= HomeWindow_Loaded;

            if (!OnboardingWizard.HasBeenShown())
            {
                ShowOnboardingWizard();
            }
        }

        private void ShowOnboardingWizard()
        {
            WizardOverlay.Visibility = Visibility.Visible;
            try
            {
                var wizard = new OnboardingWizard { Owner = this };
                wizard.ShowDialog();

                if (wizard.Completed)
                    OnboardingWizard.MarkAsShown();
            }
            finally
            {
                WizardOverlay.Visibility = Visibility.Collapsed;
            }
        }

        // ---- Navigacija preko top-nav menija ----
        private void SearchDistrictsButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 0;
            GoToDistrictSearch();
        }

        private void MyRequestsButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 1;
            GoToMyRequests();
        }

        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 2;
            GoToEvents();
        }

        private void CityObjectsButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 3;
            GoToCityObjects();
        }

        private void MeetingsButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 4;
            GoToMeetings();
        }

        private void TrustRecordButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 5;
            GoToTrustRecord();
        }

        private void CoordinatorReviewButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 6;
            GoToCoordinatorReview();
        }

        private void DonationButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = 7;
            GoToDonations();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            new ProfileWindow(_userId).Show();
            this.Close();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(null);
            SetLocation("Pomoć", "pomoc");
            ContentFrame.Navigate(new HelpPage());
        }

        /// <summary>
        /// Omogućava strancama (npr. HelpPage) da pokrenu onboarding wizard.
        /// </summary>
        public void ShowOnboardingWizardPublic() => ShowOnboardingWizard();

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.ServiceProvider.GetRequiredService<LogInForm>().Show();
            this.Close();
        }

        // ---- Kružna ◀ ▶ navigacija kroz fiksni redosled stranica ----
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = (_currentPageIndex - 1 + _pageOrder.Length) % _pageOrder.Length;
            _pageOrder[_currentPageIndex]();
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            _currentPageIndex = (_currentPageIndex + 1) % _pageOrder.Length;
            _pageOrder[_currentPageIndex]();
        }

        // ---- Stranice (svaka postavlja aktivni nav, breadcrumb/adresu i navigira) ----
        private void GoToDistrictSearch()
        {
            SetActiveNav(btnNavSearch);
            SetLocation("Pretraga kvartova", "pretraga-kvartova");
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new DistrictSearchPage(
                sp.GetRequiredService<IDistrictService>(),
                sp.GetRequiredService<ICitizenService>(),
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICountryService>(),
                _userId
            ));
        }

        private void GoToMyRequests()
        {
            SetActiveNav(btnNavRequests);
            SetLocation("Moji zahtevi", "moji-zahtevi");
            var sp = App.ServiceProvider;
            ContentFrame.Navigate(new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _userId
            ));
        }

        private void GoToEvents()
        {
            SetActiveNav(btnNavEvents);
            SetLocation("Događaji", "dogadjaji");
            ContentFrame.Navigate(new EventsPage(_userId));
        }

        private void GoToCityObjects()
        {
            SetActiveNav(btnNavCityObjects);
            SetLocation("Gradski objekti", "gradski-objekti");
            ContentFrame.Navigate(new CityObjectsPage(_userId));
        }

        private void GoToMeetings()
        {
            SetActiveNav(btnNavMeetings);
            SetLocation("Sastanci", "sastanci");
            ContentFrame.Navigate(new MeetingsPage(_userId));
        }

        private void GoToTrustRecord()
        {
            SetActiveNav(btnNavTrust);
            SetLocation("Evidencija poverenja", "evidencija-poverenja");
            ContentFrame.Navigate(new TrustRecordPage(_userId));
        }

        private void GoToCoordinatorReview()
        {
            SetActiveNav(btnNavReviews);
            SetLocation("Ocenjivanje koordinatora", "koordinator/recenzije");
            ContentFrame.Navigate(new CoordinatorReviewPage(_userId));
        }

        private void GoToDonations()
        {
            SetActiveNav(btnNavDonations);
            SetLocation("Donacije", "donacije");
            ContentFrame.Navigate(new DonationPage(_userId));
        }

        // ---- Ostale metode ----
        private void SetActiveNav(Button? button)
        {
            foreach (var btn in new[] { btnNavSearch, btnNavRequests, btnNavEvents, btnNavCityObjects, btnNavMeetings, btnNavTrust, btnNavReviews, btnNavDonations })
                btn.Background = btn == button ? System.Windows.Media.Brushes.SteelBlue : null;
        }

        private void SetLocation(string breadcrumbLabel, string addressPath)
        {
            BreadcrumbText.Text = $"KvartApp / {breadcrumbLabel}";
            AddressBarText.Text = $"kvartapp://gradjanin/{addressPath}";
        }
    }
}
