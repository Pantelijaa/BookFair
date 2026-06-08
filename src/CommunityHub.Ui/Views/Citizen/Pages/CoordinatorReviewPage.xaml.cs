using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class CoordinatorReviewPage : Page
    {
        public CoordinatorReviewPage(long userId)
        {
            InitializeComponent();

            var reviewService = App.ServiceProvider.GetRequiredService<ICoordinatorReviewService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();

            DataContext = new CoordinatorReviewViewModel(reviewService, citizenService, userId);
        }
    }
}