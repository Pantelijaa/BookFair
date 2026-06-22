using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class DonationPage : Page
    {
        public DonationPage(long userId)
        {
            InitializeComponent();

            var donationService = App.ServiceProvider.GetRequiredService<IDonationService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            var budgetCategoryService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();
            var tooltipService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();

            DataContext = new DonationViewModel(donationService, citizenService, budgetCategoryService, tooltipService, userId);
        }
    }
}