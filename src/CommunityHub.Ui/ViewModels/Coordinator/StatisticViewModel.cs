using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class StatisticViewModel : ViewModelBase
    {
        private readonly IDistrictStatisticsService _districtStatisticsService;
        private readonly IDistrictMeetingService _districtMeetingService;
        private readonly IDistrictService _districtService;
        private readonly long _coordinatorId;

        private ObservableCollection<DistrictStatisticsDto> _statistics;
        public ObservableCollection<DistrictStatisticsDto> Statistics
        {
            get => _statistics;
            set => SetProperty(ref _statistics, value);
        }

        public ICommand ScheduleCommand { get; }

        public StatisticViewModel(
            IDistrictStatisticsService districtStatisticsService,
            IDistrictMeetingService districtMeetingService,
            IDistrictService districtService,
            long coordinatorId)
        {
            _districtStatisticsService = districtStatisticsService;
            _districtMeetingService = districtMeetingService;
            _districtService = districtService;
            _coordinatorId = coordinatorId;

            _statistics = new ObservableCollection<DistrictStatisticsDto>();
            ScheduleCommand = new RelayCommand((object? parameter) => Schedule());

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var statistics = _districtStatisticsService.GetStatisticsForCoordinator(_coordinatorId);
            Statistics = new ObservableCollection<DistrictStatisticsDto>(statistics);
        }

        private void Schedule()
        {
            var scheduleDialog = new Views.Coordinator.Pages.ScheduleDialog(_coordinatorId); scheduleDialog.Show();
        }
    }
}
