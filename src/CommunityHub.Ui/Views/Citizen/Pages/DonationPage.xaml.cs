using System;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class DonationPage : Page
    {
        private readonly ITooltipHelpService _tooltipHelpService;
        private DonationViewModel Vm => (DonationViewModel)DataContext;

        public DonationPage(long userId)
        {
            InitializeComponent();

            var donationService = App.ServiceProvider.GetRequiredService<IDonationService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            var budgetCategoryService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();

            DataContext = new DonationViewModel(donationService, citizenService, budgetCategoryService, userId);

            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
            Unloaded += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;
            UpdateTooltipIcons();
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipIcons();

        private void UpdateTooltipIcons()
        {
            var vis = _tooltipHelpService.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            if (iconDonationHelp != null) iconDonationHelp.Visibility = vis;
        }

        private void DonateButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = Vm;

            // Prvo pokreni validaciju u VM-u (iznos, kategorija)
            // VM postavlja ErrorMessage ako nešto nije u redu — ne nastavljamo dalje
            if (vm.DonationAmount <= 0 || vm.SelectedCategory == null)
            {
                vm.DonateCommand.Execute(null); // VM će postaviti ErrorMessage
                return;
            }

            // Validacija prošla — prikaži potvrdu
            var categoryName = vm.SelectedCategory.Name;
            var amount = vm.DonationAmount;

            var confirm = MessageBox.Show(
                $"Da li ste sigurni da želite da uplatite {amount:N2} RSD za kategoriju \"{categoryName}\"?\n\nOva akcija se ne može poništiti.",
                "Potvrda donacije",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            vm.DonateCommand.Execute(null);
        }
    }
}