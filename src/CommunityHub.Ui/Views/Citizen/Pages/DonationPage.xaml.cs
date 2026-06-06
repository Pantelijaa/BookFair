using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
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

            DataContext = new DonationViewModel(donationService, citizenService, budgetCategoryService, userId);
        }
    }
}
