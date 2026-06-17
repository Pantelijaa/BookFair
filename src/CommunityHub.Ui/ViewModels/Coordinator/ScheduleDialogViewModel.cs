using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class ScheduleDialogViewModel : ViewModelBase
    {
        private readonly IDistrictMeetingService _districtMeetingService;
        private readonly IDistrictService _districtService;
        private readonly long _coordinatorId;

        private ObservableCollection<RegisterDistrictDto> _districts;
        private RegisterDistrictDto? _selectedDistrict;
        private string _selectedSubject = string.Empty;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _meetingTime;
        private ObservableCollection<string> _meetingSubjects;
        private string _statusMessage = string.Empty;

        public ObservableCollection<RegisterDistrictDto> Districts
        {
            get => _districts;
            set => SetProperty(ref _districts, value);
        }

        public RegisterDistrictDto? SelectedDistrict
        {
            get => _selectedDistrict;
            set => SetProperty(ref _selectedDistrict, value);
        }

        public ObservableCollection<string> MeetingSubjects
        {
            get => _meetingSubjects;
            set => SetProperty(ref _meetingSubjects, value);
        }

        public string SelectedSubject
        {
            get => _selectedSubject;
            set => SetProperty(ref _selectedSubject, value);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public string MeetingTime
        {
            get => _meetingTime;
            set { 
                SetProperty(ref _meetingTime, value);
                CommandManager.InvalidateRequerySuggested();
                }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand ScheduleCommand { get; }
        public ICommand CancelCommand { get; }

        public ScheduleDialogViewModel(
            IDistrictMeetingService districtMeetingService,
            IDistrictService districtService,
            long coordinatorId)
        {
            _districtMeetingService = districtMeetingService;
            _districtService = districtService;
            _coordinatorId = coordinatorId;
            _districts = new ObservableCollection<RegisterDistrictDto>();
            _meetingSubjects = new ObservableCollection<string>
            {
                MeetingSubject.WelcomingNewCitizens.ToString(),
                MeetingSubject.MotivatingInactiveCitizens.ToString()
            };
            _startDate = DateTime.Today;
            _endDate = DateTime.Today.AddDays(1);
            _meetingTime = new TimeSpan(10, 0, 0).ToString(); // Default 10:00 AM

            ScheduleCommand = new RelayCommand(
                (object? parameter) => Schedule(), 
                (object? parameter) => CanSchedule());
            CancelCommand = new RelayCommand((object? parameter) => Cancel());

            LoadDistricts();
        }

        private void LoadDistricts()
        {
            try
            {
                StatusMessage = $"Loading districts for coordinator {_coordinatorId}...";
                Debug.WriteLine($"[ScheduleDialogViewModel] Loading districts for coordinator: {_coordinatorId}");
                
                var districts = _districtService.GetAllByCoordinatorId(_coordinatorId);
                
                Debug.WriteLine($"[ScheduleDialogViewModel] Retrieved {districts?.Count ?? 0} districts");
                
                if (districts == null || districts.Count == 0)
                {
                    StatusMessage = "No districts found for this coordinator.";
                    Districts = new ObservableCollection<RegisterDistrictDto>();
                }
                else
                {
                    Districts = new ObservableCollection<RegisterDistrictDto>(districts);
                    StatusMessage = $"Loaded {districts.Count} district(s)";
                    
                    foreach (var district in districts)
                    {
                        Debug.WriteLine($"[ScheduleDialogViewModel] District: {district.Name} (ID: {district.Id})");
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading districts: {ex.Message}";
                Debug.WriteLine($"[ScheduleDialogViewModel] Error loading districts: {ex.Message}");
                Debug.WriteLine($"[ScheduleDialogViewModel] Stack trace: {ex.StackTrace}");
                Districts = new ObservableCollection<RegisterDistrictDto>();
            }
        }

        private bool CanSchedule()
        {
            return SelectedDistrict != null && StartDate < EndDate && StartDate >= DateTime.Now.AddDays(-1) && isTimeValid() && !string.IsNullOrEmpty(SelectedSubject);
        }

        private bool isTimeValid()
        {
            return TimeSpan.TryParse(MeetingTime, out _);
        }
        private void Schedule()
        {
            if (!CanSchedule())
                return;
            var meeting = new DistrictMeetingDto
            {
                DistrictId = SelectedDistrict!.Id,
                Subject = SelectedSubject,
                DateRangeStart = DateOnly.FromDateTime(StartDate),
                DateRangeEnd = DateOnly.FromDateTime(EndDate),
                MeetingTime = TimeOnly.FromTimeSpan(TimeSpan.Parse(MeetingTime))  // Add this - the TimeOnly for when the meeting will occur
            };

            try
            {
                _districtMeetingService.CreateDistrictMeeting(meeting);
                Cancel();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error scheduling meeting: {ex.Message}";
                Debug.WriteLine($"[ScheduleDialogViewModel] Error scheduling meeting: {ex.Message}");
                Debug.WriteLine($"[ScheduleDialogViewModel] Stack trace: {ex.StackTrace}");
            }
        }

        private void Cancel()
        {
            // This will be handled by the View (closing the dialog)
        }
    }
}
