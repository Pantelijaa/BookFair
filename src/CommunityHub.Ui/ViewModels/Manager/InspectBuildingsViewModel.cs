using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Manager.Pages;
using System.Collections.ObjectModel;

using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class InspectBuildingsViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly ISharedRoomService _sharedRoomService;
        private readonly ISharedRoomBookingRequestService _sharedRoomBookingRequestService;
        private readonly INavigationService _navigationService;
        private readonly ICurrentUserSession _currentUserSession;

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

        public SharedRoomRequestsViewModel RequestsViewModel { get; } = new SharedRoomRequestsViewModel();

        public ObservableCollection<SharedRoomBookingRequestDTO> _sharedRoomBookingRequests;
        public ObservableCollection<SharedRoomBookingRequestDTO> SharedRoomBookingRequests
        {
            get => _sharedRoomBookingRequests;
            set
            {
                SetProperty(ref _sharedRoomBookingRequests, value);
                RequestsViewModel.SetRequests(value);
            }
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

        public ICommand OpenAddSharedRoomPageCommand { get; }

        public InspectBuildingsViewModel(
            IBuildingService buildingService,
            IBuildingMembershipService membershipService, 
            ISharedRoomService sharedRoomService,
            ISharedRoomBookingRequestService sharedRoomBookingRequestService,
            ICurrentUserSession userSession,
            INavigationService navigationService)
        {
            _buildingService = buildingService;
            _membershipService = membershipService;
            _sharedRoomService = sharedRoomService;
            _sharedRoomBookingRequestService = sharedRoomBookingRequestService;
            _currentUserSession = userSession;
            _navigationService = navigationService;

            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);

            OpenAddSharedRoomPageCommand = new RelayCommand(_ => NavigateToAddSharedRoom());
        }

        private void LoadBuildingDetails(long buildingId)
        {
            OnPropertyChanged(nameof(SelectedBuildingAddress));

            var residents = _membershipService.GetResidentsInBuilding(buildingId);
            Memberships = new ObservableCollection<BuildingMembershipDto>(residents);

            var sharedRooms = _sharedRoomService.GetAllInBuilding(buildingId);
            SharedRooms = new ObservableCollection<SharedRoomDto>(sharedRooms);

            var floors = _buildingService.GetAllFloorsInBuilding(buildingId);

            var sharedRooomBookingRequests = _sharedRoomBookingRequestService.GetAllInBuilding(buildingId);
            SharedRoomBookingRequests = new ObservableCollection<SharedRoomBookingRequestDTO>(sharedRooomBookingRequests);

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

        public void NavigateToAddSharedRoom()
        {
            _navigationService.NavigateToWithData<AddSharedRoomPage, long>(
                    (page, id) => page.InitializeData(id),
                    _selectedBuilding.Id
                );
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