using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class VotingDialogViewModel : ViewModelBase
    {
        private readonly IDistrictMeetingService _districtMeetingService;
        private readonly MeetingVotingResultDto _meeting;
        private readonly bool _isWinnerVote;

        private string _statusMessage = string.Empty;
        private ObservableCollection<MeetingVotingResultDto> _meetings;

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<MeetingVotingResultDto> Meetings
        {
            get => _meetings;
            set => SetProperty(ref _meetings, value);
        }

        public ICommand OkCommand { get; }

        public VotingDialogViewModel(
            IDistrictMeetingService districtMeetingService,
            MeetingVotingResultDto meeting,
            bool isWinnerVote)
        {
            _districtMeetingService = districtMeetingService;
            _meeting = meeting;
            _isWinnerVote = isWinnerVote;
            _meetings = new ObservableCollection<MeetingVotingResultDto> { meeting };

            OkCommand = new RelayCommand((object? parameter) => Close());

            FinalizeMeeting();
        }

        private void FinalizeMeeting()
        {
            try
            {
                // Check if there are winning dates BEFORE accessing
                if (_meeting.WinningDates.Count == 0)
                {
                    // No votes - cancel the meeting
                    var dto = new DistrictMeetingDto { Id = _meeting.MeetingId };
                    _districtMeetingService.CancelDistrictMeeting(dto);
                    StatusMessage = $"Meeting {_meeting.MeetingId} in district {_meeting.DistrictName} has been cancelled (no votes).";
                    return;
                }

                // Has votes - finalize with winning date
                var meetingDto = _districtMeetingService.GetMeeting(_meeting.MeetingId);
                var finalizeDto = new DistrictMeetingDto
                {
                    Id = _meeting.MeetingId,
                    ScheduledDate = _meeting.WinningDates[0]
                };
                _districtMeetingService.FinalizeMeetingDate(finalizeDto);
                
                if (meetingDto != null)
                {
                    StatusMessage = $"Meeting {_meeting.MeetingId} in district {_meeting.DistrictName} has been scheduled at {_meeting.WinningDates[0]} {meetingDto.MeetingTime}.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error finalizing meeting: {ex.Message}";
            }
        }

        private void Close()
        {
            // This will be called when OK button is clicked
        }
    }
}
