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
        private ObservableCollection<CityObjectReservationHistoryDto> _reservationHistory = new();
        public ObservableCollection<CityObjectReservationHistoryDto> ReservationHistory
        {
            get => _reservationHistory;
            set => SetProperty(ref _reservationHistory, value);
        }

        // --- Statistics Filter ---
        private string _statisticsFilter = "месечно";
        public string StatisticsFilter
        {
            get => _statisticsFilter;
            set
            {
                if (SetProperty(ref _statisticsFilter, value))
                    LoadStatistics();
            }
        }

        private int _selectedYear = DateTime.Now.Year;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (SetProperty(ref _selectedYear, value))
                    LoadStatistics();
            }
        }

        private int _selectedMonth = DateTime.Now.Month;
        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                if (SetProperty(ref _selectedMonth, value))
                {
                    if (_statisticsFilter == "месечно")
                        LoadStatistics();
                }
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

        public List<int> AvailableYears => Enumerable.Range(DateTime.Now.Year - 5, 6).ToList();
        public List<int> AvailableMonths => Enumerable.Range(1, 12).ToList();

        // --- Commands ---
        public ICommand VoteCommand { get; }
        public ICommand RefreshCommand { get; }

        public CityObjectsViewModel(
            ICityObjectService cityObjectService,
            ICitizenService citizenService,
            long userId)
        {
            _cityObjectService = cityObjectService;
            _citizenService = citizenService;
            _userId = userId;

            VoteCommand = new RelayCommand(ExecuteVote);
            RefreshCommand = new RelayCommand(_ => LoadCityObjects());

            InitializeCitizen();
        }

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
                ReservationHistory = new ObservableCollection<CityObjectReservationHistoryDto>();
                return;
            }

            try
            {
                var history = _cityObjectService.GetReservationHistory(
                    SelectedCityObject.Id,
                    _districtId);
                ReservationHistory = new ObservableCollection<CityObjectReservationHistoryDto>(history);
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
                {
                    stats = _cityObjectService.GetMonthlyStatistics(_districtId, SelectedYear, SelectedMonth);
                }
                else
                {
                    stats = _cityObjectService.GetYearlyStatistics(_districtId, SelectedYear);
                }

                Statistics = stats;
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
                    LoadCityObjects(); // Osveži listu da vidiš nove glasove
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

        public string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Januar",
                2 => "Februar",
                3 => "Mart",
                4 => "April",
                5 => "Maj",
                6 => "Jun",
                7 => "Jul",
                8 => "Avgust",
                9 => "Septembar",
                10 => "Oktobar",
                11 => "Novembar",
                12 => "Decembar",
                _ => ""
            };
        }
    }
}