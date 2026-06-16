using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for RequestManagmentPage.xaml
    /// </summary>
    public partial class RequestManagmentPage : Page
    {
        public RequestManagmentPage(long coordinatorId)
        {
            InitializeComponent();
            var requestService = App.ServiceProvider.GetRequiredService<IDistrictAccessRequestService>();
            var districtMembershipService = App.ServiceProvider.GetRequiredService<IDistrictMembershipService>();
            this.DataContext = new RequestManagmentViewModel(requestService, districtMembershipService, coordinatorId);
        }

    }
}
