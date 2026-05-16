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
                {
                    SelectedVoteDate = value?.DateRangeStart ?? DateOnly.FromDateTime(DateTime.Today);
                    OnPropertyChanged(nameof(CanVote));
                    OnPropertyChanged(nameof(IsPreparation));
                    OnPropertyChanged(nameof(IsScheduled));
                    OnPropertyChanged(nameof(DateRangeStart));
                    OnPropertyChanged(nameof(DateRangeEnd));
                }
            }
        }

        // --- Selected preferred date for voting ---

        private DateOnly _selectedVoteDate;
        public DateOnly SelectedVoteDate
        {
            get => _selectedVoteDate;
            set => SetProperty(ref _selectedVoteDate, value);
        }

        // Convenience for DatePicker binding (uses DateTime)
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

        public bool CanVote =>
            SelectedMeeting != null &&
            SelectedMeeting.Status == "Preparation";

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

        public MeetingViewModel(IDistrictMeetingService meetingService, ICitizenService citizenService, long userId)
        {
            _meetingService = meetingService;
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

                LoadMeetings();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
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
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void CastVote()
        {
            if (SelectedMeeting == null) return;
            try
            {
                _meetingService.CastVote(new CastVoteDto
                {
                    CitizenId = _citizenId,
                    MeetingId = SelectedMeeting.Id,
                    PreferredDate = SelectedVoteDate
                });
                HasVoted = true;
                SuccessMessage = "Glas je uspešno zabeležen.";
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        private void ChangeVote()
        {
            if (SelectedMeeting == null) return;
            try
            {
                _meetingService.ChangeVote(new ChangeVoteDto
                {
                    CitizenId = _citizenId,
                    MeetingId = SelectedMeeting.Id,
                    NewPreferredDate = SelectedVoteDate
                });
                SuccessMessage = "Glas je uspešno promenjen.";
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }
    }
}