using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Controls;


namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for StatisticPage.xaml
    /// </summary>
    public partial class StatisticPage : Page
    {
        private readonly long _CoordinatorId;
        private readonly IDistrictStatisticsService _districtStatisticsService;
        public ObservableCollection<DistrictStatisticsDto> Statistics { get; }

        public StatisticPage(long coordinatorId)
        {
            InitializeComponent();
            _CoordinatorId = coordinatorId;
            _districtStatisticsService = ServiceProviderServiceExtensions.GetRequiredService<IDistrictStatisticsService>(App.ServiceProvider);
            var statistics = _districtStatisticsService.GetStatisticsForCoordinator(_CoordinatorId);
            Statistics = new ObservableCollection<DistrictStatisticsDto>(statistics);
            DataContext = this;
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}
