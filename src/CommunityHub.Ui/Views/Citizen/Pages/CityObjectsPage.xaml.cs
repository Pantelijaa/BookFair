using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class CityObjectsPage : Page
    {
        private CityObjectsViewModel _vm = null!;

        public CityObjectsPage(long userId)
        {
            InitializeComponent();

            var cityObjectService = App.ServiceProvider.GetRequiredService<ICityObjectService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();

            _vm = new CityObjectsViewModel(cityObjectService, citizenService, userId);
            DataContext = _vm;

            UpdatePeriodLabel();
        }

        // ── Tabovi Mesecna / Godisnja ──────────────────────────────────────

        private void btnMonthly_Click(object sender, RoutedEventArgs e)
        {
            _vm.StatisticsFilter = "месечно";
            btnMonthly.Style = (Style)FindResource("PrimaryButtonStyle");
            btnYearly.Style = (Style)FindResource("SecondaryButtonStyle");
            UpdatePeriodLabel();
        }

        private void btnYearly_Click(object sender, RoutedEventArgs e)
        {
            _vm.StatisticsFilter = "годишње";
            btnYearly.Style = (Style)FindResource("PrimaryButtonStyle");
            btnMonthly.Style = (Style)FindResource("SecondaryButtonStyle");
            UpdatePeriodLabel();
        }

        // ── Period navigacija ──────────────────────────────────────────────

        private void btnPrevPeriod_Click(object sender, RoutedEventArgs e)
        {
            _vm.GoToPrevPeriod();
            UpdatePeriodLabel();
        }

        private void btnNextPeriod_Click(object sender, RoutedEventArgs e)
        {
            _vm.GoToNextPeriod();
            UpdatePeriodLabel();
        }

        private void UpdatePeriodLabel()
        {
            if (txtPeriodLabel != null)
                txtPeriodLabel.Text = _vm.StatisticsPeriodLabel;
        }
    }
}