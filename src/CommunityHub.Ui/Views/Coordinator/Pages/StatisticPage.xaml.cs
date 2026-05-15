using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;


namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for StatisticPage.xaml
    /// </summary>
    public partial class StatisticPage : Page
    {
        public StatisticPage(long coordinatorId)
        {
            InitializeComponent();
            var districtStatisticsService = App.ServiceProvider.GetRequiredService<IDistrictStatisticsService>();
            var districtMeetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var districtService = App.ServiceProvider.GetRequiredService<IDistrictService>();
            
            this.DataContext = new StatisticViewModel(
                districtStatisticsService,
                districtMeetingService,
                districtService,
                coordinatorId);
        }
    }
}
