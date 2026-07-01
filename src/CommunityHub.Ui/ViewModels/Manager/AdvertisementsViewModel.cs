using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AdvertisementsViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IAdvertisementService _advertisementService;
        private readonly IAdvertisementStatisticsService _advertisementStatisticsService;
        private readonly IBackendExceptionHandler _exceptionHandler;

        private ObservableCollection<BuildingDto> _buildings;
        public ObservableCollection<BuildingDto> Buildings
        {
            get => _buildings;
            set { SetProperty(ref _buildings, value); }
        }

        private BuildingDto _selectedBuilding;
        public BuildingDto SelectedBuilding
        {
            get => _selectedBuilding;
            set
            {
                BuildingDto? previous = _selectedBuilding;
                bool changed = SetProperty(ref _selectedBuilding, value);

                if (changed && value != null)
                {
                    _exceptionHandler.Execute(
                        () => LoadAdvertisementsForSelectedBuilding(value.Id),
                        rollback: () =>
                        {
                            SetProperty(ref _selectedBuilding, previous, nameof(SelectedBuilding));
                        });
                }
            }
        }

        private void LoadAdvertisementsForSelectedBuilding(long buildingId)
        {
            LoadActiveAdvertisement(buildingId);
            LoadArchivedAdvertisement(buildingId);
            LoadMostActiveResident(buildingId);
            LoadActiveCategoryStats(buildingId);
            DateOnly oldestDate = _advertisementStatisticsService.GetOldestStartDateInBuilding(buildingId);
            LoadDateFilters(oldestDate);
        }

        private List<AdvertisementDto> _activeAdvertisements;
        public List<AdvertisementDto> ActiveAdvertisements
        {
            get => _activeAdvertisements;
            set { SetProperty(ref _activeAdvertisements, value); }
        }

        private List<AdvertisementDto> _archivedAdvertisements;
        public List<AdvertisementDto> ArchivedAdvertisements
        {
            get => _archivedAdvertisements;
            set { SetProperty(ref _archivedAdvertisements, value); }
        }

        private int _activeCount;
        public int ActiveCount
        {
            get => _activeCount;
            set { SetProperty(ref _activeCount, value); }
        }

        private int _archivedCount;
        public int ArchivedCount
        {
            get => _archivedCount;
            set { SetProperty(ref _archivedCount, value); }
        }

        private MostActiveResidentDto _mostActiveResident;
        public MostActiveResidentDto MostActiveResident
        {
            get => _mostActiveResident;
            set { SetProperty(ref _mostActiveResident, value); }
        }
        
        private Dictionary<string, int> _activeCategoryStats;
        public Dictionary<string, int> ActiveCategoryStats
        {
            get => _activeCategoryStats;
            set { SetProperty(ref _activeCategoryStats, value); }
        }

        private ObservableCollection<int> _years;
        public ObservableCollection<int> Years
        {
            get => _years;
            set { SetProperty(ref _years, value); }
        }

        private ObservableCollection<string> _months;
        public ObservableCollection<string> Months
        {
            get => _months;
            set { SetProperty(ref _months, value); }
        }

        private string _selectedMonth;
        public string SelectedMonth
        {
            get => _selectedMonth;
            set 
            { 
                string? previous = _selectedMonth;
                if (SetProperty(ref _selectedMonth, value))
                {
                    _exceptionHandler.Execute(
                        UpdateDateRange,
                        rollback: () => SetProperty(ref _selectedMonth, previous, nameof(SelectedMonth)));
                }
            }
        }

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set 
            { 
                int previous = _selectedYear;
                if (SetProperty(ref _selectedYear, value))
                {
                    _exceptionHandler.Execute(
                        UpdateDateRange,
                        rollback: () => SetProperty(ref _selectedYear, previous, nameof(SelectedYear)));
                }
            }
        }

        private bool _isMonthEnabled;
        public bool IsMonthEnabled
        {
            get => _isMonthEnabled;
            set { SetProperty(ref _isMonthEnabled, value); }
        }

        private DateOnly? _filterStartDate;
        public DateOnly? FilterStartDate
        {
            get => _filterStartDate;
            set { SetProperty(ref _filterStartDate, value); }
        }

        private DateOnly? _filterEndDate;
        public DateOnly? FilterEndDate
        {
            get => _filterEndDate;
            set { SetProperty(ref _filterEndDate, value); }
        }

        private int _requestingAdsCount;
        public int RequestingAdsCount
        {
            get => _requestingAdsCount;
            set { SetProperty(ref _requestingAdsCount, value); }
        }

        private int _offeringAdsCount; 
        public int OfferingAdsCount
        {
            get => _offeringAdsCount;
            set { SetProperty(ref _offeringAdsCount, value); }
        }

        public ICommand SetYearlyModeCommand { get; }
        public ICommand SetMonthlyModeCommand { get; }

        public AdvertisementsViewModel(IBuildingService buildingService,
            IAdvertisementService advertisementService,
            IAdvertisementStatisticsService advertisementStatisticsService,
            ICurrentUserSession currentUserSession,
            IBackendExceptionHandler exceptionHandler)
        {
            _buildingService = buildingService;
            _advertisementService = advertisementService;
            _advertisementStatisticsService = advertisementStatisticsService;
            _currentUserSession = currentUserSession;
            _exceptionHandler = exceptionHandler;
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
            SelectedBuilding = Buildings.Count > 0 ? Buildings[0] : null!;

            IsMonthEnabled = true;

            SetYearlyModeCommand = new SafeRelayCommand(_exceptionHandler, _ => { IsMonthEnabled = false; SelectedMonth = null!; UpdateDateRange(); });
            SetMonthlyModeCommand = new SafeRelayCommand(_exceptionHandler, _ => { IsMonthEnabled = true; SelectedMonth = Months[DateTime.Now.Month - 1]; UpdateDateRange(); });
        }

        private void UpdateDateRange()
        {
            if (SelectedYear == 0) return;

            if (!IsMonthEnabled || string.IsNullOrEmpty(SelectedMonth))
            {
                FilterStartDate = new DateOnly(SelectedYear, 1, 1);
                FilterEndDate = new DateOnly(SelectedYear, 12, 31);
            }
            else
            {
                int monthIndex = Months.IndexOf(SelectedMonth) + 1;
                if (monthIndex > 0)
                {
                    FilterStartDate = new DateOnly(SelectedYear, monthIndex, 1);
                    FilterEndDate = new DateOnly(SelectedYear, monthIndex, DateTime.DaysInMonth(SelectedYear, monthIndex));
                }
            }
            UpdateRangeStats();
        }

        private void UpdateRangeStats()
        {
            OfferingAdsCount = _advertisementStatisticsService.GetOfferingCountInRange(SelectedBuilding.Id, FilterStartDate!.Value, FilterEndDate!.Value);
            RequestingAdsCount = _advertisementStatisticsService.GetRequestingCountInRange(SelectedBuilding.Id, FilterStartDate.Value, FilterEndDate.Value);
            List<AdvertisementStatsGroupedDto> statsForAllCategories = _advertisementStatisticsService.GetStatsForAllCategoriesInRange(SelectedBuilding.Id, FilterStartDate.Value, FilterEndDate.Value);
            ObservableCollection<AdvertisementStatsGroupedDto> statsCollection = new ObservableCollection<AdvertisementStatsGroupedDto>(statsForAllCategories);
        }

        private void LoadDateFilters(DateOnly oldestDate)
        {
            int currentYear = DateTime.Now.Year;
            var years = new List<int>();
            for (int year = oldestDate.Year; year <= currentYear; year++)
            {
                years.Add(year);
            }
            Years = new ObservableCollection<int>(years);
            SelectedYear = currentYear;

            var months = new List<string>
            {
                "January", "February", "March", "April", "May", "June", 
                "July", "August", "September", "October", "November", "December"
            };
            Months = new ObservableCollection<string>(months);
            SelectedMonth = months[DateTime.Now.Month - 1];
        }

        private void LoadActiveAdvertisement(long buildingId)
        {
            ActiveAdvertisements = _advertisementService.GetActiveByBuildingId(buildingId);
            ActiveCount = ActiveAdvertisements.Count;
        }

        private void LoadArchivedAdvertisement(long buildingId)
        {
            ArchivedAdvertisements = _advertisementService.GetAllArchivedInBuilding(buildingId);
            ArchivedCount = ArchivedAdvertisements.Count;
        }

        private void LoadMostActiveResident(long buildingId)
        {
            MostActiveResident = _advertisementStatisticsService.GetMostActiveResidentInBuilding(buildingId);
        }

        private void LoadActiveCategoryStats(long buildingId)
        {
            ActiveCategoryStats = _advertisementStatisticsService.GetActiveCountForAllCategories(buildingId);
        }
    }
}
