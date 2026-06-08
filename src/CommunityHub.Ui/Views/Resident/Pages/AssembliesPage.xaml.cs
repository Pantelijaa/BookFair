using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    public partial class AssembliesPage : Page
    {
        private readonly AssembliesViewModel _viewModel;

        public AssembliesPage(long userId)
        {
            InitializeComponent();
            var assemblyService = App.ServiceProvider.GetRequiredService<IAssemblyService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();
            _viewModel = new AssembliesViewModel(assemblyService, membershipService, userId);
            DataContext = _viewModel;
        }
    }
}