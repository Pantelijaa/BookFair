using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for ScheduleDialog.xaml
    /// </summary>
    public partial class ScheduleDialog : Window
    {
        public ScheduleDialog(long coordinatorId)
        {
            InitializeComponent();
            var districtMeetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var districtService = App.ServiceProvider.GetRequiredService<IDistrictService>();
            var viewModel = new ScheduleDialogViewModel(
                districtMeetingService,
                districtService,
                coordinatorId
            );
            this.DataContext = viewModel;
        }

        

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
