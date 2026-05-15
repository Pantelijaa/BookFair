using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class EventsViewModel : ViewModelBase
    {
        private readonly IEventService _eventService;
        private readonly ICitizenService _citizenService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Lists ---

        private ObservableCollection<EventDto> _events = new();
        public ObservableCollection<EventDto> Events
        {
            get => _events;
            set => SetProperty(ref _events, value);
        }

        // --- Selected event ---

        private EventDto? _selectedEvent;
        public EventDto? SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                if (SetProperty(ref _selectedEvent, value))
                {
                    OnPropertyChanged(nameof(CanApply));
                    OnPropertyChanged(nameof(CanRecordAttendance));
                    OnPropertyChanged(nameof(IsPreparation));
                    OnPropertyChanged(nameof(IsFinished));
                    LoadItemStatuses();
                    LoadVolunteers();
                }
            }
        }

        // --- Item statuses for selected event (shown during application) ---

        private ObservableCollection<EventItemViewModel> _itemStatuses = new();
        public ObservableCollection<EventItemViewModel> ItemStatuses
        {
            get => _itemStatuses;
            set => SetProperty(ref _itemStatuses, value);
        }

        // --- Volunteers for selected finished event ---

        private ObservableCollection<VolunteerAttendanceDto> _volunteers = new();
        public ObservableCollection<VolunteerAttendanceDto> Volunteers
        {
            get => _volunteers;
            set => SetProperty(ref _volunteers, value);
        }

        // --- Create event fields ---

        private string _newTitle = string.Empty;
        public string NewTitle
        {
            get => _newTitle;
            set => SetProperty(ref _newTitle, value);
        }

        private string _newDescription = string.Empty;
        public string NewDescription
        {
            get => _newDescription;
            set => SetProperty(ref _newDescription, value);
        }

        private DateTime _newDate = DateTime.Today.AddDays(1);
        public DateTime NewDate
        {
            get => _newDate;
            set => SetProperty(ref _newDate, value);
        }

        private TimeSpan _newStartTime = new TimeSpan(9, 0, 0);
        public TimeSpan NewStartTime
        {
            get => _newStartTime;
            set
            {
                if (SetProperty(ref _newStartTime, value))
                    OnPropertyChanged(nameof(NewStartTimeText));
            }
        }

        public string NewStartTimeText
        {
            get => _newStartTime.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParseExact(value, @"hh\:mm", null, out var ts))
                    NewStartTime = ts;
            }
        }

        private TimeSpan _newDuration = new TimeSpan(2, 0, 0);
        public TimeSpan NewDuration
        {
            get => _newDuration;
            set
            {
                if (SetProperty(ref _newDuration, value))
                    OnPropertyChanged(nameof(NewDurationText));
            }
        }

        public string NewDurationText
        {
            get => _newDuration.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParseExact(value, @"hh\:mm", null, out var ts))
                    NewDuration = ts;
            }
        }

        private int _newMinVolunteers = 1;
        public int NewMinVolunteers
        {
            get => _newMinVolunteers;
            set => SetProperty(ref _newMinVolunteers, value);
        }

        // comma-separated list of required items entered by user
        private string _newRequiredItems = string.Empty;
        public string NewRequiredItems
        {
            get => _newRequiredItems;
            set => SetProperty(ref _newRequiredItems, value);
        }

        // --- Error / info messages ---

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        // --- Computed state ---

        public bool IsPreparation => SelectedEvent?.Status == "Preparation";
        public bool IsFinished => SelectedEvent?.Status == "Finished";

        public bool CanApply =>
            SelectedEvent != null &&
            SelectedEvent.Status == "Preparation";
        public bool CanRecordAttendance =>
            SelectedEvent != null &&
            SelectedEvent.Status == "Finished" &&
            SelectedEvent.OrganizerCitizenId == _citizenId;

        // --- Commands ---

        public ICommand CreateEventCommand { get; }
        public ICommand ApplyCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand RefreshCommand { get; }

        public EventsViewModel(IEventService eventService, ICitizenService citizenService, long userId)
        {
            _eventService = eventService;
            _citizenService = citizenService;
            _userId = userId;

            CreateEventCommand = new RelayCommand(_ => CreateEvent());
            ApplyCommand = new RelayCommand(ApplyToEvent);
            RecordAttendanceCommand = new RelayCommand(RecordAttendance);
            RefreshCommand = new RelayCommand(_ => LoadEvents());

            InitializeCitizen();
        }

        private void InitializeCitizen()
        {
            try
            {
                var citizen = _citizenService.GetByUserId(_userId);
                if (citizen == null)
                {
                    ErrorMessage = "Nije moguće učitati podatke o građaninu.";
                    return;
                }
                _citizenId = citizen.Id;
                _districtId = citizen.CurrentDistrictId ?? 0;

                if (_districtId == 0)
                {
                    ErrorMessage = "Niste član nijednog kvarta.";
                    return;
                }

                LoadEvents();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public void LoadEvents()
        {
            if (_districtId == 0) return;
            try
            {
                var list = _eventService.GetByDistrict(_districtId);
                Events = new ObservableCollection<EventDto>(list);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void LoadItemStatuses()
        {
            if (SelectedEvent == null)
            {
                ItemStatuses = new ObservableCollection<EventItemViewModel>();
                return;
            }

            var vms = SelectedEvent.RequiredItems
                .Select(i => new EventItemViewModel(i))
                .ToList();
            ItemStatuses = new ObservableCollection<EventItemViewModel>(vms);
        }

        private void LoadVolunteers()
        {
            if (SelectedEvent == null || SelectedEvent.Status != "Finished")
            {
                Volunteers = new ObservableCollection<VolunteerAttendanceDto>();
                return;
            }

            try
            {
                var list = _eventService.GetVolunteers(SelectedEvent.Id);
                Volunteers = new ObservableCollection<VolunteerAttendanceDto>(list);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void CreateEvent()
        {
            try
            {
                var itemNames = NewRequiredItems
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                var dto = new CreateEventDto
                {
                    OrganizerCitizenId = _citizenId,
                    DistrictId = _districtId,
                    Title = NewTitle.Trim(),
                    Description = NewDescription.Trim(),
                    Date = NewDate,
                    StartTime = NewStartTime,
                    Duration = NewDuration,
                    MinVolunteers = NewMinVolunteers,
                    RequiredItemNames = itemNames
                };

                _eventService.Create(dto);

                SuccessMessage = "Događaj je uspešno kreiran.";
                ErrorMessage = string.Empty;
                ResetCreateForm();
                LoadEvents();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        // Called from View with selected item ids
        public void SubmitApplication(System.Collections.Generic.List<long> selectedItemIds)
        {
            if (SelectedEvent == null) return;
            try
            {
                var dto = new SubmitApplicationDto
                {
                    CitizenId = _citizenId,
                    EventId = SelectedEvent.Id,
                    SelectedItemIds = selectedItemIds
                };
                _eventService.SubmitApplication(dto);
                SuccessMessage = "Prijava je uspešno podneta.";
                ErrorMessage = string.Empty;
                LoadEvents();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        // parameter: VolunteerAttendanceDto with WasPresent set by View
        private void ApplyToEvent(object? parameter)
        {
            // Delegation: View opens apply window, calls SubmitApplication directly
        }

        // parameter: VolunteerAttendanceDto
        private void RecordAttendance(object? parameter)
        {
            if (parameter is not VolunteerAttendanceDto vol || SelectedEvent == null) return;
            try
            {
                var dto = new RecordAttendanceDto
                {
                    OrganizerCitizenId = _citizenId,
                    EventId = SelectedEvent.Id,
                    VolunteerCitizenId = vol.CitizenId,
                    WasPresent = vol.WasPresent ?? false
                };
                _eventService.RecordAttendance(dto);
                SuccessMessage = "Prisustvo je zabeleženo.";
                ErrorMessage = string.Empty;
                LoadVolunteers();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        private void ResetCreateForm()
        {
            NewTitle = string.Empty;
            NewDescription = string.Empty;
            NewDate = DateTime.Today.AddDays(1);
            NewStartTime = new TimeSpan(9, 0, 0);
            NewDuration = new TimeSpan(2, 0, 0);
            NewMinVolunteers = 1;
            NewRequiredItems = string.Empty;
        }
    }

    /// <summary>
    /// Wraps EventItemDto and adds IsSelected for checkbox binding during application.
    /// </summary>
    public class EventItemViewModel : ViewModelBase
    {
        public long Id { get; }
        public string Name { get; }
        public bool IsTaken { get; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public string StatusLabel => IsTaken ? "✓ Već rezervisano" : "Slobodno";

        public EventItemViewModel(EventItemDto dto)
        {
            Id = dto.Id;
            Name = dto.Name;
            IsTaken = dto.IsTaken;
            _isSelected = false;
        }
    }
}