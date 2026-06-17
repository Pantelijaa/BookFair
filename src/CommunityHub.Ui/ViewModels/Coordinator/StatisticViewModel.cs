using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator.Pages;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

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

        private ObservableCollection<DistrictMeetingDto> _meetings;
        public ObservableCollection<DistrictMeetingDto> Meetings
        {
            get => _meetings;
            set => SetProperty(ref _meetings, value);
        }

        private string _meetingReminder;
        public string MeetingReminder
        {
            get => _meetingReminder;
            set => SetProperty(ref _meetingReminder, value);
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
            _meetings = new ObservableCollection<DistrictMeetingDto>();
            _meetingReminder = string.Empty;
            ScheduleCommand = new RelayCommand((object? parameter) => Schedule());

            LoadStatistics();
            LoadMeetings();
            CheckDistrictsMeetingNeeds();
            CheckAndOpenVotingDialogs();
        }

        private void LoadStatistics()
        {
            var statistics = _districtStatisticsService.GetStatisticsForCoordinator(_coordinatorId);
            Statistics = new ObservableCollection<DistrictStatisticsDto>(statistics);
        }

        private void LoadMeetings()
        {
            var meetings = _districtMeetingService.GetAllMeetingsForCoordinator(_coordinatorId);
            Meetings = new ObservableCollection<DistrictMeetingDto>(meetings);
        }

        private void CheckDistrictsMeetingNeeds()
        {
            var districtsNeedingMeeting = _districtStatisticsService.GetDistrictIdsNeedingMeeting(_coordinatorId);

            if (districtsNeedingMeeting?.Count > 0)
            {
                var welcoming = districtsNeedingMeeting
                    .Where(d => d.Subject.Equals("WelcomingNewCitizens"))
                    .Select(d => d.DistrictName)
                    .ToList();

                var motivating = districtsNeedingMeeting
                    .Where(d => d.Subject.Equals("MotivatingInactiveCitizens"))
                    .Select(d => d.DistrictName)
                    .ToList();

                var reminderLines = new List<string>();

                if (welcoming.Count > 0)
                {
                    reminderLines.Add("Preporučuje se sastanak za dobrodošlicu u sledećim kvartovima:");
                    reminderLines.Add(string.Join(", ", welcoming));
                }

                if (motivating.Count > 0)
                {
                    reminderLines.Add("Preporučuje se sastanak za motivaciju u sledećim kvartovima:");
                    reminderLines.Add(string.Join(", ", motivating));
                }

                MeetingReminder = string.Join(Environment.NewLine, reminderLines);
            }
            else
            {
                MeetingReminder = "Nije potreno organizovati sastanke.";
            }
        }

        private void CheckAndOpenVotingDialogs()
        {
            var noVotes = _districtMeetingService.GetNoVotes(_coordinatorId);
            var winnerVotes = _districtMeetingService.GetWinnerVotes(_coordinatorId);
            var tiedVotes = _districtMeetingService.GetTiedVotes(_coordinatorId);

            // Open VotingDialog for each no-vote meeting
            foreach (var vote in noVotes)
            {
                var votingDialog = new VotingDialog(vote, _coordinatorId, false);
                votingDialog.ShowDialog();
            }

            // Open VotingDialog for each winner-vote meeting
            foreach (var vote in winnerVotes)
            {
                var votingDialog = new VotingDialog(vote, _coordinatorId, true);
                votingDialog.ShowDialog();
            }

            // Open VotingResolutionDialog for tied votes
            foreach(var vote in tiedVotes)
            {
                var viewModel = new VotingTiebreakerDialogViewModel(_districtMeetingService, vote);
                var dialog = new VotingTiebreakerDialog(viewModel);
                dialog.ShowDialog();
            }
            LoadMeetings();
        }

        private void Schedule()
        {
            var scheduleDialog = new Views.Coordinator.Pages.ScheduleDialog(_coordinatorId);
            scheduleDialog.ShowDialog();
            LoadMeetings();
        }

    }
}
