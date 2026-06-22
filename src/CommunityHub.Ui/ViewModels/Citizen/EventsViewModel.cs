using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    /// <summary>
    /// Holds form fields for creating a new event.
    /// </summary>
    public class CreateEventFormViewModel : ViewModelBase
    {
        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private DateTime _date = DateTime.Today.AddDays(1);
        public DateTime Date
        {
            get => _date;
            set => SetProperty(ref _date, value);
        }

        private TimeSpan _startTime = new TimeSpan(9, 0, 0);
        public TimeSpan StartTime
        {
            get => _startTime;
            set
            {
                // Osiguraj da je vrijeme válida vrijednost
                var validValue = value < TimeSpan.Zero ? TimeSpan.Zero : value;
                if (SetProperty(ref _startTime, validValue))
                    OnPropertyChanged(nameof(StartTimeText));
            }
        }

        public string StartTimeText
        {
            get => _startTime.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParseExact(value, @"hh\:mm", null, out var ts))
                    StartTime = ts;
            }
        }

        private TimeSpan _duration = new TimeSpan(2, 0, 0);
        public TimeSpan Duration
        {
            get => _duration;
            set
            {
                // Osiguraj da je trajanje veće od 0
                var validValue = value <= TimeSpan.Zero ? new TimeSpan(1, 0, 0) : value;
                if (SetProperty(ref _duration, validValue))
                {
                    OnPropertyChanged(nameof(DurationText));
                    OnPropertyChanged(nameof(DurationHours));
                    OnPropertyChanged(nameof(DurationMinutes));
                }
            }
        }

        public string DurationText
        {
            get => _duration.ToString(@"hh\:mm");
            set
            {
                if (TimeSpan.TryParseExact(value, @"hh\:mm", null, out var ts))
                    Duration = ts;
            }
        }

        // Numerički stepperi za trajanje (sati / minuti)
        public int DurationHours
        {
            get => _duration.Hours;
            set
            {
                var h = value < 0 ? 0 : (value > 23 ? 23 : value);
                Duration = new TimeSpan(h, _duration.Minutes, 0);
            }
        }

        public int DurationMinutes
        {
            get => _duration.Minutes;
            set
            {
                var m = value < 0 ? 0 : (value > 59 ? 59 : value);
                Duration = new TimeSpan(_duration.Hours, m, 0);
            }
        }

        private int _minVolunteers = 1;
        public int MinVolunteers
        {
            get => _minVolunteers;
            set
            {
                // Osiguraj da je vrijednost minimalno 1
                if (value < 1)
                    SetProperty(ref _minVolunteers, 1);
                else
                    SetProperty(ref _minVolunteers, value);
            }
        }

        private string _requiredItems = string.Empty;
        public string RequiredItems
        {
            get => _requiredItems;
            set => SetProperty(ref _requiredItems, value);
        }

        public void Reset()
        {
            Title = string.Empty;
            Description = string.Empty;
            Date = DateTime.Today.AddDays(1);
            StartTime = new TimeSpan(9, 0, 0);
            Duration = new TimeSpan(2, 0, 0);
            MinVolunteers = 1;
            RequiredItems = string.Empty;
        }
    }

    public class EventsViewModel : ViewModelBase
    {
        private readonly IEventService _eventService;
        private readonly ICitizenService _citizenService;
        private readonly IDistrictService _districtService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        public CreateEventFormViewModel Form { get; } = new();

        // --- Lists ---

        private List<EventDto> _allEvents = new();
        public IReadOnlyList<EventDto> AllEvents => _allEvents;

        private string _districtName = string.Empty;
        public string DistrictName
        {
            get => _districtName;
            set => SetProperty(ref _districtName, value);
        }

        private ObservableCollection<EventDto> _events = new();
        public ObservableCollection<EventDto> Events
        {
            get => _events;
            set => SetProperty(ref _events, value);
        }

        private string _statusFilter = "Svi";
        public string StatusFilter
        {
            get => _statusFilter;
            set
            {
                if (SetProperty(ref _statusFilter, value))
                    ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            var filtered = string.IsNullOrEmpty(StatusFilter) || StatusFilter == "Svi"
                ? _allEvents
                : _allEvents.Where(e => e.Status == StatusFilter).ToList();
            Events = new ObservableCollection<EventDto>(filtered);
        }

        // --- Selected event ---

        private EventDto? _selectedEvent;
        public EventDto? SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                if (SetProperty(ref _selectedEvent, value))
                    OnSelectedEventChanged();
            }
        }

        private void OnSelectedEventChanged()
        {
            OnPropertyChanged(nameof(CanApply));
            OnPropertyChanged(nameof(CanRecordAttendance));
            OnPropertyChanged(nameof(IsPreparation));
            OnPropertyChanged(nameof(IsFinished));
            OnPropertyChanged(nameof(IsScheduled));
            OnPropertyChanged(nameof(IsCancelled));
            OnPropertyChanged(nameof(HasAlreadyApplied));
            LoadItemStatuses();
            LoadVolunteers();
        }

        // --- Item statuses for selected event ---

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

        // --- Messages ---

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
        public bool IsScheduled => SelectedEvent?.Status == "Scheduled";
        public bool IsCancelled => SelectedEvent?.Status == "Cancelled";

        public bool HasAlreadyApplied =>
            SelectedEvent != null && SelectedEvent.ApplicantCitizenIds.Contains(_citizenId);

        public bool CanApply =>
            SelectedEvent != null && SelectedEvent.Status == "Preparation" && !HasAlreadyApplied;

        public bool CanRecordAttendance =>
            SelectedEvent != null &&
            SelectedEvent.Status == "Finished" &&
            SelectedEvent.OrganizerCitizenId == _citizenId;

        // --- Commands ---

        public ICommand CreateEventCommand { get; }
        public ICommand ApplyCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand RefreshCommand { get; }

        public EventsViewModel(IEventService eventService, ICitizenService citizenService,
            IDistrictService districtService, long userId)
        {
            _eventService = eventService;
            _citizenService = citizenService;
            _districtService = districtService;
            _userId = userId;

            CreateEventCommand = new RelayCommand(_ => CreateEvent());
            ApplyCommand = new RelayCommand(_ => { });
            RecordAttendanceCommand = new RelayCommand(RecordAttendance);
            RefreshCommand = new RelayCommand(_ => LoadEvents());

            InitializeCitizen();
        }

        private void InitializeCitizen()
        {
            try
            {
                ResolveCitizenContext();
                if (string.IsNullOrEmpty(ErrorMessage)) LoadEvents();
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void ResolveCitizenContext()
        {
            var citizen = _citizenService.GetByUserId(_userId);
            if (citizen == null) { ErrorMessage = "Nije moguće učitati podatke o građaninu."; return; }
            _citizenId = citizen.Id;
            _districtId = citizen.CurrentDistrictId ?? 0;
            DistrictName = _districtId != 0
                ? (_districtService.GetByIdWithStreets(_districtId)?.Name
                   ?? citizen.CurrentDistrictName
                   ?? string.Empty)
                : string.Empty;
            if (_districtId == 0)
            {
                ErrorMessage = "Niste član nijednog kvarta.";
                return;
            }
        }

        public void LoadEvents()
        {
            if (_districtId == 0) return;
            try
            {
                var list = _eventService.GetByDistrict(_districtId);
                _allEvents = list ?? new List<EventDto>();
                ApplyFilter();
                ErrorMessage = string.Empty;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void LoadItemStatuses()
        {
            if (SelectedEvent == null) { ItemStatuses = new ObservableCollection<EventItemViewModel>(); return; }
            var vms = SelectedEvent.RequiredItems.Select(i => new EventItemViewModel(i)).ToList();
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
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void CreateEvent() =>
            ExecuteAction(CreateAndReload, "Događaj je uspešno kreiran.");

        private void CreateAndReload()
        {
            // Validacija prije slanja
            if (string.IsNullOrWhiteSpace(Form.Title))
                throw new InvalidOperationException("Naziv događaja je obavezan.");

            if (string.IsNullOrWhiteSpace(Form.Description))
                throw new InvalidOperationException("Opis događaja je obavezan.");

            if (Form.MinVolunteers < 1)
                throw new InvalidOperationException("Minimalan broj volontera mora biti najmanje 1.");

            if (Form.Duration <= TimeSpan.Zero)
                throw new InvalidOperationException("Trajanje događaja mora biti veće od 0.");

            var requiredItems = ParseRequiredItems(Form.RequiredItems);
            if (requiredItems.Count == 0)
                throw new InvalidOperationException("Morate dodati najmanje jednu potrebnu stvar.");

            var eventDateTime = Form.Date.Add(Form.StartTime);
            if (eventDateTime <= DateTime.Now)
                throw new InvalidOperationException("Datum i vrijeme događaja moraju biti u budućnosti.");

            _eventService.Create(BuildCreateEventDto());
            Form.Reset();
            LoadEvents();
        }

        private CreateEventDto BuildCreateEventDto() => new CreateEventDto
        {
            OrganizerCitizenId = _citizenId,
            DistrictId = _districtId,
            Title = Form.Title.Trim(),
            Description = Form.Description.Trim(),
            Date = Form.Date,
            StartTime = Form.StartTime,
            Duration = Form.Duration,
            MinVolunteers = Form.MinVolunteers,
            RequiredItemNames = ParseRequiredItems(Form.RequiredItems)
        };

        private static System.Collections.Generic.List<string> ParseRequiredItems(string raw)
        {
            return raw.Split(',',
                System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries)
                .ToList();
        }

        public void SubmitApplication(System.Collections.Generic.List<long> selectedItemIds)
        {
            if (SelectedEvent == null) return;
            ExecuteAction(() =>
            {
                _eventService.SubmitApplication(new SubmitApplicationDto
                {
                    CitizenId = _citizenId,
                    EventId = SelectedEvent.Id,
                    SelectedItemIds = selectedItemIds
                });
                LoadEvents();
            }, "Prijava je uspešno podneta.");
        }

        private void RecordAttendance(object? parameter)
        {
            if (parameter is not VolunteerAttendanceDto vol || SelectedEvent == null) return;
            ExecuteAction(() =>
            {
                _eventService.RecordAttendance(new RecordAttendanceDto
                {
                    OrganizerCitizenId = _citizenId,
                    EventId = SelectedEvent.Id,
                    VolunteerCitizenId = vol.CitizenId,
                    WasPresent = vol.WasPresent ?? false
                });
                LoadVolunteers();
            }, "Prisustvo je zabeleženo.");
        }

        private void ExecuteAction(Action action, string successMsg)
        {
            try { action(); SuccessMessage = successMsg; ErrorMessage = string.Empty; }
            catch (Exception ex) { ErrorMessage = ex.Message; SuccessMessage = string.Empty; }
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
