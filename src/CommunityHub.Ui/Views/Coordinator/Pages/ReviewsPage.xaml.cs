using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for ReviewsPage.xaml
    /// </summary>
    public partial class ReviewsPage : Page
    {
        public ReviewsPage(long coordinatorId)
        {
            InitializeComponent();
            var reviewService = App.ServiceProvider.GetRequiredService<ICoordinatorReviewService>();
            var viewModel = new ReviewPageViewModel(coordinatorId, reviewService);
            DataContext = viewModel;
        }
    }
}
