using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Manager.Pages;
using System.Collections.ObjectModel;
using System.Windows.Input;


namespace CommunityHub.Ui.ViewModels.Manager
{
    public class ScheduleAssemblyViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly IAssemblyService _assemblyService;
        private readonly INavigationService _navigationService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

        private ObservableCollection<BuildingDto> _buildings = new();
        public ObservableCollection<BuildingDto> Buildings
        {
            get => _buildings;
            set => SetProperty(ref _buildings, value);
        }

        private BuildingDto? _selectedBuilding;
        public BuildingDto? SelectedBuilding
        {
            get => _selectedBuilding;
            set => SetProperty(ref _selectedBuilding, value);
        }

        private DateTime? _scheduledDateTime = null;
        public DateTime? ScheduledDateTime
        {
            get => _scheduledDateTime;
            set => SetProperty(ref _scheduledDateTime, value);
        }

        private DateTime? _scheduledDate = null;
        public DateTime? ScheduledDate
        {
            get => _scheduledDate;
            set
            {
                if (SetProperty(ref _scheduledDate, value))
                    UpdateScheduledDateTime();
            }
        }

        private TimeSpan _scheduledTime = new TimeSpan(18, 0, 0);
        public TimeSpan ScheduledTime
        {
            get => _scheduledTime;
            set
            {
                if (SetProperty(ref _scheduledTime, value))
                    UpdateScheduledDateTime();
            }
        }

        public ObservableCollection<string> AvailableTimes { get; } = new ObservableCollection<string>
        {
            "08:00", "09:00", "10:00", "11:00", "12:00",
            "13:00", "14:00", "15:00", "16:00", "17:00",
            "18:00", "19:00", "20:00"
        };

        private string _selectedTimeString = "18:00";
        public string SelectedTimeString
        {
            get => _selectedTimeString;
            set
            {
                if (SetProperty(ref _selectedTimeString, value))
                {
                    if (TimeSpan.TryParseExact(value, @"hh\:mm", null, out var ts))
                        ScheduledTime = ts;
                }
            }
        }

        private string _themeInput = string.Empty;
        public string ThemeInput
        {
            get => _themeInput;
            set => SetProperty(ref _themeInput, value);
        }

        public ObservableCollection<string> Themes { get; } = new ObservableCollection<string>();

        public ICommand AddThemeCommand { get; }
        public ICommand RemoveThemeCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ScheduleCommand { get; }

        public ScheduleAssemblyViewModel(
            IBuildingService buildingService,
            IAssemblyService assemblyService,
            INavigationService navigationService,
            ICurrentUserSession currentUserSession,
            IPopupService popupService,
            ITranslationService translationService)
        {

            _buildingService = buildingService;
            _assemblyService = assemblyService;
            _navigationService = navigationService;
            _currentUserSession = currentUserSession;
            _popupService = popupService;
            _translationService = translationService;

            LoadBuildings();

            AddThemeCommand = new RelayCommand(_ => AddTheme(), _ => !string.IsNullOrWhiteSpace(ThemeInput));
            RemoveThemeCommand = new RelayCommand(theme => RemoveTheme(theme as string));
            CancelCommand = new RelayCommand(_ => NaviagteBack());
            ScheduleCommand = new RelayCommand(_ => Schedule(), _ => CanSchedule());

        }

        private void AddTheme()
        {
            var trimmed = ThemeInput.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                Themes.Add(trimmed);
                ThemeInput = string.Empty;
            }
        }

        private void RemoveTheme(string? theme)
        {
            if (theme != null)
                Themes.Remove(theme);
        }

        private void Schedule()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmScheduleAssemblyMessage"],
                _translationService["ConfirmScheduleAssemblyTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["ScheduleAssemblyCancelledMessage"], kind: ToastKind.Info);
                return;
            }
            var scheduleDto = new ScheduleAssemblyDto
            {
                ManagerId = _currentUserSession.UserId,
                BuildingId = SelectedBuilding!.Id,
                ScheduledTime = ScheduledDateTime!.Value,
                Themes = Themes.ToList()
            };

            _assemblyService.Schedule(scheduleDto);
            _popupService.ShowToast(_translationService["ScheduleAssemblySuccessMessage"], kind: ToastKind.Success);
            NaviagteBack();
        }

        private bool CanSchedule()
        {
            return SelectedBuilding != null && ScheduledDate.HasValue && Themes.Count > 0;
        }

        private void UpdateScheduledDateTime()
        {
            if (_scheduledDate.HasValue)
                ScheduledDateTime = _scheduledDate.Value.Date + _scheduledTime;
            else
                ScheduledDateTime = null;
        }

        private void LoadBuildings()
        {
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
        }

        private void NaviagteBack()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmCancelScheduleAssemblyMessage"],
                _translationService["ConfirmCancelScheduleAssemblyTitle"]);

            if (!confirmed) 
            {                
                return;
            }
            _popupService.ShowToast(_translationService["ScheduleAssemblyCancelledMessage"], kind: ToastKind.Info);
            _navigationService.NavigateTo(typeof(AssemblyPage));
        }
    }
}
