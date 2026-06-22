using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class CoordinatorReviewPage : Page
    {
        public CoordinatorReviewPage(long userId)
        {
            InitializeComponent();

            // Sva drajvovanja i servisi idu direktno u ViewModel
            var reviewService = App.ServiceProvider.GetRequiredService<ICoordinatorReviewService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            var tooltipService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();

            DataContext = new CoordinatorReviewViewModel(reviewService, citizenService, tooltipService, userId);
        }
    }
}