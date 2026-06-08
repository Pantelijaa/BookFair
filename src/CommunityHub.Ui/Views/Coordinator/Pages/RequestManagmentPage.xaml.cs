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

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Please select a request to reject.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var reasonDialog = new RejectionReasonDialog();
            if (reasonDialog.ShowDialog() == true)
            {
                if (this.DataContext is RequestManagmentViewModel viewModel)
                {
                    viewModel.RejectionReason = reasonDialog.RejectionReason;
                }
            }
        }

    }
}
