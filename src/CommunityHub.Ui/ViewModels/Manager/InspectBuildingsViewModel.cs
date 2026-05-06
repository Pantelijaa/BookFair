using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class InspectBuildingsViewModel : INotifyPropertyChanged
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly ISharedRoomService _sharedRoomService;

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<BuildingDto> _buildings;
        public ObservableCollection<BuildingDto> Buildings
        {
            get => _buildings;
            set { _buildings = value; OnPropertyChanged(nameof(Buildings)); }
        }

        private BuildingDto _selectedBuilding;
        public BuildingDto SelectedBuilding
        {
            get => _selectedBuilding;
            set
            {
                _selectedBuilding = value;
                OnPropertyChanged(nameof(SelectedBuilding));
                if (_selectedBuilding != null)
                {
                    LoadBuildingDetails(_selectedBuilding.Id);
                }
            }
        }

        private ObservableCollection<BuildingMembershipDto> _memberships;
        public ObservableCollection<BuildingMembershipDto> Memberships
        {
            get => _memberships;
            set { _memberships = value; OnPropertyChanged(nameof(Memberships)); }
        }

        private ObservableCollection<FloorDisplayItem> _floorsDisplay;
        public ObservableCollection<FloorDisplayItem> FloorsDisplay
        {
            get => _floorsDisplay;
            set { _floorsDisplay = value; OnPropertyChanged(nameof(FloorsDisplay)); }
        }

        private ObservableCollection<SharedRoomDto> _sharedRooms;
        public ObservableCollection<SharedRoomDto> SharedRooms
        {
            get => _sharedRooms;
            set { _sharedRooms = value; OnPropertyChanged(nameof(SharedRooms)); }
        }

        private int _totalApartmentsCount;
        public int TotalApartmentsCount
        {
            get => _totalApartmentsCount;
            set { _totalApartmentsCount = value; OnPropertyChanged(nameof(TotalApartmentsCount)); }
        }

        private int _occupiedApartmentsCount;
        public int OccupiedApartmentsCount
        {
            get => _occupiedApartmentsCount;
            set { _occupiedApartmentsCount = value; OnPropertyChanged(nameof(OccupiedApartmentsCount)); }
        }

        public string SelectedBuildingAddress => SelectedBuilding != null 
            ? $"{SelectedBuilding.Street} {SelectedBuilding.StreetNumber}, {SelectedBuilding.NeighborhoodName} · {SelectedBuilding.CityName}, {SelectedBuilding.CountryName}"
            : string.Empty;

        public InspectBuildingsViewModel(IBuildingService buildingService, IBuildingMembershipService membershipService,ISharedRoomService sharedRoomService, ICurrentUserSession userSession)
        {
            _buildingService = buildingService;
            _membershipService = membershipService;
            _sharedRoomService = sharedRoomService;

            var buildingsList = _buildingService.GetAllByManagerId(userSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
        }

        private void LoadBuildingDetails(long buildingId)
        {
            OnPropertyChanged(nameof(SelectedBuildingAddress));

            var residents = _membershipService.GetResidentsInBuilding(buildingId);
            Memberships = new ObservableCollection<BuildingMembershipDto>(residents);

            var sharedRooms = _sharedRoomService.GetAllInBuilding(buildingId);
            SharedRooms = new ObservableCollection<SharedRoomDto>(sharedRooms);

            var floors = _buildingService.GetAllFloorsInBuilding(buildingId);

            PopulateFloorsDisplay(floors, residents);
        }

        private void PopulateFloorsDisplay(List<FloorDto> floors, List<BuildingMembershipDto> residents)
        {
            ObservableCollection<FloorDisplayItem> displayFloors = new();
            int totalApartments = 0;
            int occupiedApartments = 0;

            foreach (var floor in floors)
            {
                var fDisplay = new FloorDisplayItem { FloorNumber = floor.Number, Apartments = new ObservableCollection<ApartmentDisplayItem>() };
                foreach (var aptNum in floor.ApartmentNumbers)
                {
                    totalApartments++;
                    bool isOccupied = residents.Any(r => r.ApartmentNumber == aptNum);
                    if (isOccupied) occupiedApartments++;

                    fDisplay.Apartments.Add(new ApartmentDisplayItem { Number = aptNum, IsOccupied = isOccupied });
                }
                displayFloors.Add(fDisplay);
            }

            FloorsDisplay = displayFloors;
            TotalApartmentsCount = totalApartments;
            OccupiedApartmentsCount = occupiedApartments;
        }
    }

    public class FloorDisplayItem
    {
        public int FloorNumber { get; set; }
        public ObservableCollection<ApartmentDisplayItem> Apartments { get; set; }
    }

    public class ApartmentDisplayItem
    {
        public int Number { get; set; }
        public bool IsOccupied { get; set; }
    }
}