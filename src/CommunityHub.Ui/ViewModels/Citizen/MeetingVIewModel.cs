using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class MeetingViewModel : ViewModelBase
    {
        private readonly IDistrictMeetingService _meetingService;
        private readonly IVotingService _votingService;
        private readonly ICitizenService _citizenService;
        private readonly ITooltipHelpService _tooltipHelpService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Kolekcije i selekcija ---
        private ObservableCollection<DistrictMeetingDto> _meetings = new();
        public ObservableCollection<DistrictMeetingDto> Meetings
        {
            get => _meetings;
            set => SetProperty(ref _meetings, value);
        }

        private DistrictMeetingDto? _selectedMeeting;
        public DistrictMeetingDto? SelectedMeeting
        {
            get => _selectedMeeting;
            set
            {
                if (SetProperty(ref _selectedMeeting, value))
                    NotifyMeetingDependents(value);
            }
        }

        private void NotifyMeetingDependents(DistrictMeetingDto? meeting)
        {
            if (meeting == null)
            {
                SelectedVoteDate = DateOnly.FromDateTime(DateTime.Today);
                _lastPersistedVoteDate = DateOnly.FromDateTime(DateTime.Today);
                HasVoted = false;
            }
            else
            {
                var existingVote = _votingService.GetExistingVote(_citizenId, meeting.Id);
                if (existingVote.HasValue)
                {
                    SelectedVoteDate = existingVote.Value;
                    _lastPersistedVoteDate = existingVote.Value;
                    HasVoted = true;
                }
                else
                {
                    SelectedVoteDate = meeting.DateRangeStart;
                    _lastPersistedVoteDate = meeting.DateRangeStart;
                    HasVoted = false;
                }
            }
            OnPropertyChanged(nameof(CanVote));
            OnPropertyChanged(nameof(IsPreparation));
            OnPropertyChanged(nameof(IsScheduled));
            OnPropertyChanged(nameof(DateRangeStart));
            OnPropertyChanged(nameof(DateRangeEnd));
        }

        // --- Datumi i provera opsega (Clamping) ---
        private DateOnly _selectedVoteDate;
        private DateOnly _lastPersistedVoteDate;

        public DateOnly SelectedVoteDate
        {
            get => _selectedVoteDate;
            set
            {
                if (SetProperty(ref _selectedVoteDate, value))
                {
                    OnPropertyChanged(nameof(SelectedVoteDateAsDateTime));
                    OnPropertyChanged(nameof(CurrentVoteDisplay));
                }
            }
        }

        public DateTime SelectedVoteDateAsDateTime
        {
            get => SelectedVoteDate.ToDateTime(TimeOnly.MinValue);
            set
            {
                var targetDate = DateOnly.FromDateTime(value);

                // Ako je sastanak izabran, osiguravamo da datum ne izađe iz opsega sastanka
                if (SelectedMeeting != null)
                {
                    if (targetDate < SelectedMeeting.DateRangeStart)
                        targetDate = SelectedMeeting.DateRangeStart;
                    else if (targetDate > SelectedMeeting.DateRangeEnd)
                        targetDate = SelectedMeeting.DateRangeEnd;
                }

                SelectedVoteDate = targetDate;

                // Eksplicitno osvežavamo UI jer je setter možda korigovao vrednost
                OnPropertyChanged(nameof(SelectedVoteDateAsDateTime));
            }
        }

        public DateTime DateRangeStart => SelectedMeeting?.DateRangeStart.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
        public DateTime DateRangeEnd => SelectedMeeting?.DateRangeEnd.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;

        // --- Stanja ekrana ---
        public bool IsTooltipEnabled => _tooltipHelpService.IsEnabled;
        public bool IsPreparation => SelectedMeeting?.Status == "Preparation";
        public bool IsScheduled => SelectedMeeting?.Status == "Scheduled";
        public bool CanVote => SelectedMeeting != null && SelectedMeeting.Status == "Preparation" && !SelectedMeeting.IsVotingDeadlinePassed;
        public string CurrentVoteDisplay => SelectedVoteDate == default ? "Nije odabran" : SelectedVoteDate.ToString("dd.MM.yyyy");

        private bool _hasVoted;
        public bool HasVoted
        {
            get => _hasVoted;
            set
            {
                if (SetProperty(ref _hasVoted, value))
                    OnPropertyChanged(nameof(CanVote));
            }
        }

        // --- Poruke ---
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

        // --- Komande ---
        public ICommand CastVoteCommand { get; }
        public ICommand ChangeVoteCommand { get; }
        public ICommand RefreshCommand { get; }

        public MeetingViewModel(IDistrictMeetingService meetingService, IVotingService votingService,
            ICitizenService citizenService, ITooltipHelpService tooltipHelpService, long userId)
        {
            _meetingService = meetingService;
            _votingService = votingService;
            _citizenService = citizenService;
            _tooltipHelpService = tooltipHelpService;
            _userId = userId;

            _tooltipHelpService.Changed += (s, e) => OnPropertyChanged(nameof(IsTooltipEnabled));

            CastVoteCommand = new RelayCommand(_ => CastVote());
            ChangeVoteCommand = new RelayCommand(_ => ChangeVote());
            RefreshCommand = new RelayCommand(_ => LoadMeetings());

            InitializeCitizen();
        }

        private void InitializeCitizen()
        {
            try
            {
                ResolveCitizenContext();
                if (string.IsNullOrEmpty(ErrorMessage)) LoadMeetings();
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void ResolveCitizenContext()
        {
            var citizen = _citizenService.GetByUserId(_userId);
            if (citizen == null) { ErrorMessage = "Nije moguće učitati podatke o građaninu."; return; }
            _citizenId = citizen.Id;
            _districtId = citizen.CurrentDistrictId ?? 0;
            if (_districtId == 0) ErrorMessage = "Niste član nijednog kvarta.";
        }

        public void LoadMeetings()
        {
            if (_districtId == 0) return;
            try
            {
                var list = _meetingService.GetAllMeetingsForDistrict(_districtId);
                Meetings = new ObservableCollection<DistrictMeetingDto>(list);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void CastVote()
        {
            if (SelectedMeeting == null) return;
            try
            {
                _votingService.CastVote(new CastVoteDto
                {
                    CitizenId = _citizenId,
                    MeetingId = SelectedMeeting.Id,
                    PreferredDate = SelectedVoteDate
                });
                HasVoted = true;
                _lastPersistedVoteDate = SelectedVoteDate;
                SuccessMessage = "Operacija je uspešno izvršena.";
                ErrorMessage = string.Empty;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; SuccessMessage = string.Empty; }
        }

        private void ChangeVote()
        {
            if (SelectedMeeting == null) return;
            var oldVoteDate = _lastPersistedVoteDate;
            try
            {
                _votingService.ChangeVote(new ChangeVoteDto
                {
                    CitizenId = _citizenId,
                    MeetingId = SelectedMeeting.Id,
                    NewPreferredDate = SelectedVoteDate
                });
                _lastPersistedVoteDate = SelectedVoteDate;
                SuccessMessage = "Glas je uspešno izmenjen.";
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                SelectedVoteDate = oldVoteDate;
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }
    }
}