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
    public class CityObjectsViewModel : ViewModelBase
    {
        private readonly ICityObjectService _cityObjectService;
        private readonly ICitizenService _citizenService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- City Objects List ---
        private ObservableCollection<CityObjectDto> _cityObjects = new();
        public ObservableCollection<CityObjectDto> CityObjects
        {
            get => _cityObjects;
            set => SetProperty(ref _cityObjects, value);
        }

        // --- Selected City Object ---
        private CityObjectDto? _selectedCityObject;
        public CityObjectDto? SelectedCityObject
        {
            get => _selectedCityObject;
            set
            {
                if (SetProperty(ref _selectedCityObject, value))
                    OnSelectedCityObjectChanged();
            }
        }

        private void OnSelectedCityObjectChanged()
        {
            LoadReservationHistory();
            OnPropertyChanged(nameof(CanVote));
        }

        // --- Reservation History ---
        private ObservableCollection<CityObjectReservationDto> _reservationHistory = new();
        public ObservableCollection<CityObjectReservationDto> ReservationHistory
        {
            get => _reservationHistory;
            set => SetProperty(ref _reservationHistory, value);
        }

        // --- Statistics Filter i period ---
        private string _statisticsFilter = "месечно";
        public string StatisticsFilter
        {
            get => _statisticsFilter;
            set
            {
                if (SetProperty(ref _statisticsFilter, value))
                {
                    // Reset period na tekuci kad se promeni tip
                    _currentYear = DateTime.Today.Year;
                    _currentMonth = DateTime.Today.Month;

                    // Obaveštavamo UI da su se promenili filteri i labela
                    NotifyFilterAndPeriodChanged();
                    LoadStatistics();
                }
            }
        }

        // Helperi koje XAML koristi za automatsko aktiviranje stilova dugmića
        public bool IsMonthlySelected => StatisticsFilter == "месечно";
        public bool IsYearlySelected => StatisticsFilter == "годиšnje";

        private int _currentYear = DateTime.Today.Year;
        private int _currentMonth = DateTime.Today.Month;

        public int CurrentYear => _currentYear;
        public int CurrentMonth => _currentMonth;

        public string StatisticsPeriodLabel
        {
            get
            {
                if (StatisticsFilter == "месечно")
                {
                    var months = new[] { "", "Januar", "Februar", "Mart", "April", "Maj", "Jun",
                                         "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar" };
                    return $"{months[_currentMonth]} {_currentYear}";
                }
                return _currentYear.ToString();
            }
        }

        // --- Statistics ---
        private CityObjectReservationStatisticsDto? _statistics;
        public CityObjectReservationStatisticsDto? Statistics
        {
            get => _statistics;
            set => SetProperty(ref _statistics, value);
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

        // --- Computed State ---
        public bool CanVote => SelectedCityObject != null;
        public bool HasReservationHistory => ReservationHistory.Count > 0;
        public bool HasStatisticsObjects => Statistics?.ObjectVisitCounts?.Count > 0;

        // --- Nove i postojeće Komande ---
        public ICommand VoteCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SelectObjectCommand { get; }
        public ICommand SetMonthlyFilterCommand { get; }
        public ICommand SetYearlyFilterCommand { get; }
        public ICommand PrevPeriodCommand { get; }
        public ICommand NextPeriodCommand { get; }

        public CityObjectsViewModel(
            ICityObjectService cityObjectService,
            ICitizenService citizenService,
            long userId)
        {
            _cityObjectService = cityObjectService;
            _citizenService = citizenService;
            _userId = userId;

            // Inicijalizacija starih komandi
            VoteCommand = new RelayCommand(ExecuteVote);
            RefreshCommand = new RelayCommand(_ => LoadCityObjects());
            SelectObjectCommand = new RelayCommand(obj => SelectedCityObject = obj as CityObjectDto);

            // Inicijalizacija novih komandi koje menjaju Code-Behind evente
            SetMonthlyFilterCommand = new RelayCommand(_ => StatisticsFilter = "месечно");
            SetYearlyFilterCommand = new RelayCommand(_ => StatisticsFilter = "годиšnje");
            PrevPeriodCommand = new RelayCommand(_ => ExecutePrevPeriod());
            NextPeriodCommand = new RelayCommand(_ => ExecuteNextPeriod());

            InitializeCitizen();
        }

        private void ExecutePrevPeriod()
        {
            if (StatisticsFilter == "месечно")
            {
                _currentMonth--;
                if (_currentMonth < 1) { _currentMonth = 12; _currentYear--; }
            }
            else
            {
                _currentYear--;
            }
            NotifyFilterAndPeriodChanged();
            LoadStatistics();
        }

        private void ExecuteNextPeriod()
        {
            if (StatisticsFilter == "месечно")
            {
                _currentMonth++;
                if (_currentMonth > 12) { _currentMonth = 1; _currentYear++; }
            }
            else
            {
                _currentYear++;
            }
            NotifyFilterAndPeriodChanged();
            LoadStatistics();
        }

        private void NotifyFilterAndPeriodChanged()
        {
            OnPropertyChanged(nameof(StatisticsPeriodLabel));
            OnPropertyChanged(nameof(IsMonthlySelected));
            OnPropertyChanged(nameof(IsYearlySelected));
        }

        // --- Ostatak tvoje logike (servisi, učitavanje) ostaje nepromenjen ---
        private void InitializeCitizen()
        {
            try
            {
                ResolveCitizenContext();
                if (string.IsNullOrEmpty(ErrorMessage))
                {
                    LoadCityObjects();
                    LoadStatistics();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ResolveCitizenContext()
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
        }

        public void LoadCityObjects()
        {
            if (_districtId == 0) return;
            try
            {
                var objects = _cityObjectService.GetCityObjectsByDistrict(_districtId);
                CityObjects = new ObservableCollection<CityObjectDto>(objects);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void LoadReservationHistory()
        {
            if (SelectedCityObject == null)
            {
                ReservationHistory = new ObservableCollection<CityObjectReservationDto>();
                return;
            }
            try
            {
                var history = _cityObjectService.GetReservationHistory(
                    SelectedCityObject.Id, _districtId);
                ReservationHistory = new ObservableCollection<CityObjectReservationDto>(history);
                OnPropertyChanged(nameof(HasReservationHistory));
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public void LoadStatistics()
        {
            if (_districtId == 0) return;
            try
            {
                CityObjectReservationStatisticsDto stats;
                if (StatisticsFilter == "месечно")
                    stats = _cityObjectService.GetMonthlyStatistics(_districtId, _currentYear, _currentMonth);
                else
                    stats = _cityObjectService.GetYearlyStatistics(_districtId, _currentYear);

                Statistics = stats;
                OnPropertyChanged(nameof(HasStatisticsObjects));
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ExecuteVote(object? parameter)
        {
            if (SelectedCityObject == null) return;
            try
            {
                bool success = _cityObjectService.VoteForCityObject(_citizenId, SelectedCityObject.Id);
                if (success)
                {
                    SuccessMessage = "Uspešno ste glasali za gradski objekat!";
                    ErrorMessage = string.Empty;
                    LoadCityObjects();
                }
                else
                {
                    ErrorMessage = "Već ste glasali za ovaj objekat.";
                    SuccessMessage = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }
    }
}