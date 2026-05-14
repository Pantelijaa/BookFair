using System.Collections.ObjectModel;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class StatisticViewModel : ViewModelBase
    {
        private readonly IDistrictStatisticsService _districtStatisticsService;
        private readonly long _coordinatorId;

        private ObservableCollection<DistrictStatisticsDto> _statistics;
        public ObservableCollection<DistrictStatisticsDto> Statistics
        {
            get => _statistics;
            set => SetProperty(ref _statistics, value);
        }

        public StatisticViewModel(
            IDistrictStatisticsService districtStatisticsService,
            long coordinatorId)
        {
            _districtStatisticsService = districtStatisticsService;
            _coordinatorId = coordinatorId;

            _statistics = new ObservableCollection<DistrictStatisticsDto>();

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var statistics = _districtStatisticsService.GetStatisticsForCoordinator(_coordinatorId);
            Statistics = new ObservableCollection<DistrictStatisticsDto>(statistics);
        }
        private void Schedule()
        {

        }
    }
}
