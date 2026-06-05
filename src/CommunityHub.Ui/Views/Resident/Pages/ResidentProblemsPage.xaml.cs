using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    public partial class ResidentProblemsPage : Page
    {
        private readonly ResidentProblemsViewModel _viewModel;

        public ResidentProblemsPage(long userId)
        {
            InitializeComponent();

            var problemService = App.ServiceProvider.GetRequiredService<IProblemService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();

            _viewModel = new ResidentProblemsViewModel(problemService, membershipService, userId);
            DataContext = _viewModel;
        }
    }
}
