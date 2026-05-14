using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AdvertisementsViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _currentUserSession;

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
            }
        }

        public AdvertisementsViewModel(
            IBuildingService buildingService,
            ICurrentUserSession currentUserSession)
        {
            _buildingService = buildingService;
            _currentUserSession = currentUserSession;
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
            SelectedBuilding = Buildings.Count > 0 ? Buildings[0] : null!;
        }
    }
}
