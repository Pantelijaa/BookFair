using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Localization;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Manager.Pages;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{

    public class AssemblyViewModel : ViewModelBase
    {
        private readonly IAssemblyService _assemblyService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly INavigationService _navigationService;
        private readonly ITranslationService _translationService;
        private readonly IPopupService _popupService;

        private ObservableCollection<AssemblyItemViewModel> _assemblies = new();
        public ObservableCollection<AssemblyItemViewModel> Assemblies
        {
            get => _assemblies;
            set => SetProperty(ref _assemblies, value);
        }

        public ICommand GenerateReportCommand { get; }

        public AssemblyViewModel(IAssemblyService assemblyService, ICurrentUserSession currentUserSession, INavigationService navigationService, ITranslationService translationService, IPopupService popupService)
        {
            _assemblyService = assemblyService;
            _currentUserSession = currentUserSession;
            _navigationService = navigationService;
            _translationService = translationService;
            _popupService = popupService;

            GenerateReportCommand = new RelayCommand(_ => OpenGenerateReportPage());

            LoadAssemblies();
        }

        private void LoadAssemblies()
        {
            var dtos = _assemblyService.GetAllForManager(_currentUserSession.UserId);
            var items = new ObservableCollection<AssemblyItemViewModel>();

            foreach (var dto in dtos)
                items.Add(MapToViewModel(dto));

            Assemblies = items;
        }

        private AssemblyItemViewModel MapToViewModel(AssemblyDto dto)
        {
            var item = new AssemblyItemViewModel
            {
                Id = dto.Id,
                Address = dto.HeldAtAddress,
                FormattedDateTime = dto.ScheduledTime.ToString("d.M.yyyy. 'u' H:mm"),
                Status = dto.Status,
            };

            foreach (var theme in dto.InitalThemes)
                item.InitialThemes.Add(new InitialThemeItemViewModel
                {
                    Description = theme.Description
                });

            foreach (var suggested in dto.SuggestedThemes)
            {
                var themeVm = new SuggestedThemeItemViewModel
                {
                    Id = suggested.Id,
                    AssemblyId = dto.Id,
                    Description = suggested.Description,
                    OnApprovalChanged = OnThemeApprovalChanged
                };
                themeVm.SetApprovedSilently(suggested.IsApproved);
                item.SuggestedThemes.Add(themeVm);
            }

            int total = dto.ApartmentResponses.Count;
            int accepted = dto.ApartmentResponses.Count(r => r.HasAccepted);
            item.AttendanceSummary = $"{accepted}/{total} {_translationService["BuldingCardApartments"]}";
            item.AttendancePercent = total > 0 ? (accepted / (double)total) * 348.0 : 0;

            foreach (var response in dto.ApartmentResponses)
                item.ApartmentResponses.Add(new ApartmentAttendanceViewModel
                {
                    Label = $"{_translationService["InitCapApartment"]} {response.ApartmentNumber}",
                    HasAccepted = response.HasAccepted
                });

            return item;
        }

        private void OnThemeApprovalChanged(long assemblyId, long themeId, bool isApproved)
        {
            if (!isApproved)
            {
                _popupService.ShowToast(_translationService["CannotUnapprovedTheme"], kind: ToastKind.Warning);
                return;
            }

            var theme = Assemblies
                .SelectMany(a => a.SuggestedThemes)
                .FirstOrDefault(t => t.Id == themeId);

            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmApproveThemeMessage"],
                _translationService["ConfirmApproveThemeTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["ApprovalCancelled"], kind: ToastKind.Info);
                theme?.SetApprovedSilently(!isApproved);
                theme?.RaiseIsApprovedChanged();
                return;
            }

            bool success = _assemblyService.ApproveSuggestedTheme(assemblyId, themeId);

            if (!success)
            {
                theme?.SetApprovedSilently(!isApproved);
                theme?.RaiseIsApprovedChanged();
                _popupService.ShowToast(_translationService["ErrorApprovingTheme"], kind: ToastKind.Error);
                return;
            }

            theme?.SetApprovedSilently(!isApproved);
            theme?.RaiseIsApprovedChanged();

            if (success && isApproved)
            {
                _popupService.ShowToast(_translationService["CompletedAddingAssemblyTheme"], kind: ToastKind.Success);
            }
            LoadAssemblies();
        }

        private void OpenGenerateReportPage()
        {
            _navigationService.NavigateTo(typeof(AssemblyReportPage));
        }
    }

    public class AssemblyItemViewModel : ViewModelBase
    {
        public long Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public string FormattedDateTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public ObservableCollection<InitialThemeItemViewModel> InitialThemes { get; set; } = new();
        public ObservableCollection<SuggestedThemeItemViewModel> SuggestedThemes { get; set; } = new();
        public string AttendanceSummary { get; set; } = string.Empty;
        public double AttendancePercent { get; set; }
        public ObservableCollection<ApartmentAttendanceViewModel> ApartmentResponses { get; set; } = new();

        private double _attendanceWidth;
        public double AttendanceWidth
        {
            get { return _attendanceWidth; }
            set
            {
                if (SetProperty(ref _attendanceWidth, value))
                {
                    OnPropertyChanged(nameof(AttendanceWidth));
                }
            }
        }
    }

    public class InitialThemeItemViewModel
    {
        public string Description { get; set; } = string.Empty;
    }

    public class SuggestedThemeItemViewModel : ViewModelBase
    {
        public long Id { get; set; }
        public long AssemblyId { get; set; }
        public string Description { get; set; } = string.Empty;

        public Action<long, long, bool>? OnApprovalChanged { get; set; }

        private bool _isApproved;
        public bool IsApproved
        {
            get => _isApproved;
            set
            {
                if (!SetProperty(ref _isApproved, value)) return;
                OnApprovalChanged?.Invoke(AssemblyId, Id, value);
                if (!value)
                {
                    SetApprovedSilently(true);
                    RaiseIsApprovedChanged();
                }
            }
        }

        public void SetApprovedSilently(bool value) => _isApproved = value;
        public void RaiseIsApprovedChanged() => OnPropertyChanged(nameof(IsApproved));
    }

    public class ApartmentAttendanceViewModel
    {
        public string Label { get; set; } = string.Empty;
        public bool HasAccepted { get; set; }
    }
}
