using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class DateSelectionItem
    {
        public DateOnly Date { get; set; }
        public bool IsSelected { get; set; }
    }

    public class VotingTiebreakerDialogViewModel : ViewModelBase
    {
        private readonly IDistrictMeetingService _districtMeetingService;
        private readonly MeetingVotingResultDto _meeting;

        private ObservableCollection<DateSelectionItem> _dateOptions;
        private DateSelectionItem? _selectedDate;
        private string _statusMessage = string.Empty;
        private bool _isFinalized;
        private string _meetingId = string.Empty;
        private string _districtName = string.Empty;

        public ObservableCollection<DateSelectionItem> DateOptions
        {
            get => _dateOptions;
            set => SetProperty(ref _dateOptions, value);
        }

        public DateSelectionItem? SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (_selectedDate != null)
                {
                    _selectedDate.IsSelected = false;
                }
                SetProperty(ref _selectedDate, value);
                if (_selectedDate != null)
                {
                    _selectedDate.IsSelected = true;
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsFinalized
        {
            get => _isFinalized;
            set => SetProperty(ref _isFinalized, value);
        }

        public string MeetingId
        {
            get => _meetingId;
            set => SetProperty(ref _meetingId, value);
        }

        public string DistrictName
        {
            get => _districtName;
            set => SetProperty(ref _districtName, value);
        }

        public ICommand OkCommand { get; }

        public VotingTiebreakerDialogViewModel(
            IDistrictMeetingService districtMeetingService,
            MeetingVotingResultDto meeting)
        {
            _districtMeetingService = districtMeetingService;
            _meeting = meeting;

            _dateOptions = new ObservableCollection<DateSelectionItem>();

            // Initialize properties from meeting data
            MeetingId = meeting.MeetingId.ToString();
            DistrictName = meeting.DistrictName;

            LoadDateOptions();

            OkCommand = new RelayCommand(
                (object? parameter) => FinalizeMeeting(),
                (object? parameter) => CanFinalize());
        }

        private void LoadDateOptions()
        {
            foreach (var date in _meeting.WinningDates)
            {
                _dateOptions.Add(new DateSelectionItem { Date = date, IsSelected = false });
            }

            // Select the first date by default
            if (_dateOptions.Count > 0)
            {
                SelectedDate = _dateOptions[0];
            }
        }

        private bool CanFinalize()
        {
            return SelectedDate != null && !IsFinalized;
        }

        private void FinalizeMeeting()
        {
            try
            {
                if (SelectedDate == null)
                {
                    StatusMessage = "Please select a date before finalizing.";
                    return;
                }

                var meetingDto = _districtMeetingService.GetMeeting(_meeting.MeetingId);
                var dto = new DistrictMeetingDto
                {
                    Id = _meeting.MeetingId,
                    ScheduledDate = SelectedDate.Date
                };
                _districtMeetingService.FinalizeMeetingDate(dto);

                // Get the scheduled time from the meeting
                if (meetingDto != null)
                {
                    StatusMessage = $"Meeting {_meeting.MeetingId} in district {_meeting.DistrictName} has been scheduled at {SelectedDate.Date} {meetingDto.MeetingTime}.";
                }
                else
                {
                    StatusMessage = $"Meeting {_meeting.MeetingId} in district {_meeting.DistrictName} has been scheduled at {SelectedDate.Date}.";
                }

                IsFinalized = true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error finalizing meeting: {ex.Message}";
            }
        }
    }
}
