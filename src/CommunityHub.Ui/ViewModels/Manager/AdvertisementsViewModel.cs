using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AdvertisementsViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IAdvertisementService _advertisementService;
        private readonly IAdvertisementStatisticsService _advertisementStatisticsService;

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
                SetProperty(ref _selectedBuilding, value);
                if (value != null)
                {
                    LoadActiveAdvertisement(_selectedBuilding.Id);
                    LoadArchivedAdvertisement(_selectedBuilding.Id);
                    LoadMostActiveResident(_selectedBuilding.Id);
                    LoadActiveCategoryStats(_selectedBuilding.Id);
                }
            }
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

        public AdvertisementsViewModel(
            IBuildingService buildingService,
            IAdvertisementService advertisementService,
            IAdvertisementStatisticsService advertisementStatisticsService,
            ICurrentUserSession currentUserSession)
        {
            _buildingService = buildingService;
            _advertisementService = advertisementService;
            _advertisementStatisticsService = advertisementStatisticsService;
            _currentUserSession = currentUserSession;
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
            SelectedBuilding = Buildings.Count > 0 ? Buildings[0] : null!;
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
            ActiveCategoryStats = _advertisementStatisticsService.GetActiveAdvertisementCountForAllCategories(buildingId);
        }
    }
}
