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
    }
}