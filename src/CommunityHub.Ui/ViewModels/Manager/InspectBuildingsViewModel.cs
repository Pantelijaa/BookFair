using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class InspectBuildingsViewModel : INotifyPropertyChanged
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _membershipService;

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

        public InspectBuildingsViewModel(IBuildingService buildingService, IBuildingMembershipService membershipService, long managerId, long? initialBuildingId = null)
        {
            _buildingService = buildingService;
            _membershipService = membershipService;

            var buildingsList = _buildingService.GetAllByManagerId(managerId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);

            if (Buildings.Any())
            {
                if (initialBuildingId.HasValue)
                {
                    SelectedBuilding = Buildings.FirstOrDefault(b => b.Id == initialBuildingId.Value) ?? Buildings.First();
                }
                else
                {
                    SelectedBuilding = Buildings.First();
                }
            }
        }

        private void LoadBuildingDetails(long buildingId)
        {
            OnPropertyChanged(nameof(SelectedBuildingAddress));

            var residents = _membershipService.GetResidentsInBuilding(buildingId);
            Memberships = new ObservableCollection<BuildingMembershipDto>(residents);

            var floors = _buildingService.GetFloorsByBuildingId(buildingId);

            var displayFloors = new ObservableCollection<FloorDisplayItem>();
            int totalApts = 0;
            int occupiedApts = 0;

            foreach (var floor in floors)
            {
                var fDisplay = new FloorDisplayItem { FloorNumber = floor.Number, Apartments = new ObservableCollection<ApartmentDisplayItem>() };
                foreach (var aptNum in floor.ApartmentNumbers)
                {
                    totalApts++;
                    bool isOccupied = residents.Any(r => r.ApartmentNumber == aptNum);
                    if (isOccupied) occupiedApts++;

                    fDisplay.Apartments.Add(new ApartmentDisplayItem
                    {
                        Number = aptNum,
                        IsOccupied = isOccupied
                    });
                }
                displayFloors.Add(fDisplay);
            }

            FloorsDisplay = displayFloors;
            TotalApartmentsCount = totalApts;
            OccupiedApartmentsCount = occupiedApts;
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