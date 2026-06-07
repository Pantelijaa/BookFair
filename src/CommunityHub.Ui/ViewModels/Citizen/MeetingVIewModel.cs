using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class MeetingViewModel : ViewModelBase
    {
        private readonly IDistrictMeetingService _meetingService;
        private readonly IVotingService _votingService;
        private readonly ICitizenService _citizenService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Meeting list ---

        private ObservableCollection<DistrictMeetingDto> _meetings = new();
        public ObservableCollection<DistrictMeetingDto> Meetings
        {
            get => _meetings;
            set => SetProperty(ref _meetings, value);
        }

        // --- Selected meeting ---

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
                // Ucitaj postojeci glas iz baze — ako je glasao, prikazi taj datum
                var existingVote = _votingService.GetExistingVote(_citizenId, meeting.Id);
                if (existingVote.HasValue)
                {
                    SelectedVoteDate = existingVote.Value;
                    _lastPersistedVoteDate = existingVote.Value;  // Spremi kao sačuvani glas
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

        // --- Voting date ---

        private DateOnly _selectedVoteDate;
        private DateOnly _lastPersistedVoteDate;  // Čuva zadnji uspješno sačuvani glas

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
                SelectedVoteDate = DateOnly.FromDateTime(value);
                OnPropertyChanged(nameof(SelectedVoteDateAsDateTime));
            }
        }

        public DateTime DateRangeStart =>
            SelectedMeeting?.DateRangeStart.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;

        public DateTime DateRangeEnd =>
            SelectedMeeting?.DateRangeEnd.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;

        // --- State ---

        public bool IsPreparation => SelectedMeeting?.Status == "Preparation";
        public bool IsScheduled => SelectedMeeting?.Status == "Scheduled";
        public bool CanVote => SelectedMeeting != null
            && SelectedMeeting.Status == "Preparation"
            && !SelectedMeeting.IsVotingDeadlinePassed;

        public string CurrentVoteDisplay =>
            SelectedVoteDate == default
                ? "Nije odabran"
                : SelectedVoteDate.ToString("dd.MM.yyyy");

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

        // --- Commands ---

        public ICommand CastVoteCommand { get; }
        public ICommand ChangeVoteCommand { get; }
        public ICommand RefreshCommand { get; }

        public MeetingViewModel(IDistrictMeetingService meetingService, IVotingService votingService, ICitizenService citizenService, long userId)
        {
            _meetingService = meetingService;
            _votingService = votingService;
            _citizenService = citizenService;
            _userId = userId;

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
            ExecuteVoteAction(() => _votingService.CastVote(new CastVoteDto
            {
                CitizenId = _citizenId,
                MeetingId = SelectedMeeting.Id,
                PreferredDate = SelectedVoteDate
            }));
            if (string.IsNullOrEmpty(ErrorMessage))
            {
                HasVoted = true;
                _lastPersistedVoteDate = SelectedVoteDate;  // Spremi kao sačuvani glas nakon uspjeha
            }
        }

        private void ChangeVote()
        {
            if (SelectedMeeting == null) return;

            // Spremi zadnji sačuvani glas - ako promjena neće uspjeti, vratićemo se na njega
            var oldVoteDate = _lastPersistedVoteDate;

            try
            {
                _votingService.ChangeVote(new ChangeVoteDto
                {
                    CitizenId = _citizenId,
                    MeetingId = SelectedMeeting.Id,
                    NewPreferredDate = SelectedVoteDate
                });
                // Promjena je uspješna - spremi novi datum kao sačuvani
                _lastPersistedVoteDate = SelectedVoteDate;
                SuccessMessage = "Glas je uspešno izmenjen.";
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                // Vrati stari glas ako promjena nije uspjela
                SelectedVoteDate = oldVoteDate;
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        private void ExecuteVoteAction(Action action)
        {
            try { action(); SuccessMessage = "Operacija je uspešno izvršena."; ErrorMessage = string.Empty; }
            catch (Exception ex) { ErrorMessage = ex.Message; SuccessMessage = string.Empty; }
        }
    }
}