using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Manager.Pages;
using System.Collections.ObjectModel;
using System.Windows.Documents;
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
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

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

        public ObservableCollection<BookingRequestItemViewModel> SharedRoomBookingRequests = new ObservableCollection<BookingRequestItemViewModel>();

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

        private ObservableCollection<BookingRequestItemViewModel> _filteredRequests;

        public ObservableCollection<BookingRequestItemViewModel> FilteredRequests
        {
            get => _filteredRequests;
            set { SetProperty(ref _filteredRequests, value); }
        }

        private int _totalCount;
        public int TotalCount
        {
            get => _totalCount;
            set { SetProperty(ref _totalCount, value); }
        }

        private int _pendingCount;
        public int PendingCount
        {
            get => _pendingCount;
            set { SetProperty(ref _pendingCount, value); }
        }

        private int _resolvedCount;
        public int ResolvedCount
        {
            get => _resolvedCount;
            set { SetProperty(ref _resolvedCount, value); }
        }

        private int _dateChangeCount;
        public int DateChangeCount
        {
            get => _dateChangeCount;
            set { SetProperty(ref _dateChangeCount, value); }
        }

        public ICommand FilterAllCommand { get; }
        public ICommand FilterPendingCommand { get; }
        public ICommand FilterResolvedCommand { get; }
        public ICommand FilterDateChangeCommand { get; }

        public ICommand OpenAddSharedRoomPageCommand { get; }

        public InspectBuildingsViewModel(
            IBuildingService buildingService,
            IBuildingMembershipService membershipService,
            ISharedRoomService sharedRoomService,
            ISharedRoomBookingRequestService sharedRoomBookingRequestService,
            ICurrentUserSession userSession,
            INavigationService navigationService,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _buildingService = buildingService;
            _membershipService = membershipService;
            _sharedRoomService = sharedRoomService;
            _sharedRoomBookingRequestService = sharedRoomBookingRequestService;
            _currentUserSession = userSession;
            _navigationService = navigationService;
            _popupService = popupService;
            _translationService = translationService;

            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);

            OpenAddSharedRoomPageCommand = new RelayCommand(_ => NavigateToAddSharedRoom());
            FilterAllCommand = new RelayCommand(_ => ApplyFilter("All"));
            FilterPendingCommand = new RelayCommand(_ => ApplyFilter("Pending"));
            FilterResolvedCommand = new RelayCommand(_ => ApplyFilter("Resolved"));
            FilterDateChangeCommand = new RelayCommand(_ => ApplyFilter("DateChange"));
        }

        private void LoadBuildingDetails(long buildingId)
        {
            OnPropertyChanged(nameof(SelectedBuildingAddress));

            var residents = _membershipService.GetResidentsInBuilding(buildingId);
            Memberships = new ObservableCollection<BuildingMembershipDto>(residents);

            var sharedRooms = _sharedRoomService.GetAllInBuilding(buildingId);
            SharedRooms = new ObservableCollection<SharedRoomDto>(sharedRooms);

            var floors = _buildingService.GetAllFloorsInBuilding(buildingId);

            List<SharedRoomBookingRequestDTO> sharedRooomBookingRequestsDtos = _sharedRoomBookingRequestService.GetAllInBuilding(buildingId);
            LoadRequestsData(sharedRooomBookingRequestsDtos);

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


        public void LoadRequestsData(List<SharedRoomBookingRequestDTO> requests)
        {
            SharedRoomBookingRequests.Clear();
            foreach (var dto in requests)
            {
                SharedRoomBookingRequests.Add(new BookingRequestItemViewModel(dto, this));
            }

            TotalCount = SharedRoomBookingRequests.Count;
            PendingCount = SharedRoomBookingRequests.Count(r => r.Status == "Pending");
            ResolvedCount = SharedRoomBookingRequests.Count(r => r.Status == "Approved" || r.Status == "Rejected");
            DateChangeCount = SharedRoomBookingRequests.Count(r => r.Status == "DateChange");


            ApplyFilter("All");
        }

        private void ApplyFilter(string filter)
        {
            if (SharedRoomBookingRequests == null) return;

            if (filter == "All")
            {
                FilteredRequests = new ObservableCollection<BookingRequestItemViewModel>(SharedRoomBookingRequests);
            }
            else if (filter == "Pending")
            {
                FilteredRequests = new ObservableCollection<BookingRequestItemViewModel>(SharedRoomBookingRequests.Where(r => r.Status == "Pending"));
            }
            else if (filter == "Resolved")
            {
                FilteredRequests = new ObservableCollection<BookingRequestItemViewModel>(SharedRoomBookingRequests.Where(r => r.Status == "Approved" || r.Status == "Rejected"));
            }
            else if (filter == "DateChange")
            {
                FilteredRequests = new ObservableCollection<BookingRequestItemViewModel>(SharedRoomBookingRequests.Where(r => r.Status == "DateChange"));
            }
        }

        public void ProccessRequest(BookingRequestItemViewModel request)
        {
            if (request.SelectedWindow == null) return;

            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmProcessBookingRequestMessage"],
                _translationService["ConfirmProcessBookingRequestTitle"]);

            if (!confirmed) {
                _popupService.ShowToast(_translationService["BookingRequestCancelledMessage"], kind: ToastKind.Info);
                return;
            }

            DateOnly startDate = request.SelectedWindow.StartDate;
            DateOnly endDate = request.SelectedWindow.EndDate;

            if (request.RoomType == "OneDay")
            {
                _sharedRoomBookingRequestService.ApproveSingleDayRequestForDate(request.Id, startDate);
            }
            else
            {
                _sharedRoomBookingRequestService.ChangeDatesForMultiDayRequest(request.Id, startDate, endDate);
            }

            _popupService.ShowToast(_translationService["BookingRequestProcessedMessage"], kind: ToastKind.Success);
            List<SharedRoomBookingRequestDTO> updated = _sharedRoomBookingRequestService.GetAllInBuilding(_selectedBuilding.Id);
            LoadRequestsData(updated);
        }

        public void RejectRequest(BookingRequestItemViewModel request)
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmRejectBookingRequestMessage"],
                _translationService["ConfirmRejectBookingRequestTitle"]);

            if (!confirmed) {
                _popupService.ShowToast(_translationService["BookingRequestRejectedCancelledMessage"], kind: ToastKind.Info);
                return;
            }

            _sharedRoomBookingRequestService.Reject(request.Id);
            _popupService.ShowToast(_translationService["BookingRequestRejectedMessage"], kind: ToastKind.Success);
            List<SharedRoomBookingRequestDTO> sharedRooomBookingRequestsDtos = _sharedRoomBookingRequestService.GetAllInBuilding(_selectedBuilding.Id);
            LoadRequestsData(sharedRooomBookingRequestsDtos);
        }

        public ObservableCollection<AvailableWindow> LoadAvailableBookingDatesForRequest(BookingRequestItemViewModel request)
        {
            DateOnly startDate = DateOnly.Parse(request.StartDate);
            DateOnly endDate = DateOnly.Parse(request.EndDate);
            var availableDateRanges = _sharedRoomBookingRequestService.GetRecommendedDays(request.RoomId, startDate, endDate);
            var windows = availableDateRanges.Select(d => new AvailableWindow(
                DateOnly.Parse(d.StartDate),
                DateOnly.Parse(d.EndDate),
                request.RoomType
            ));
            return new ObservableCollection<AvailableWindow>(windows);
        }
    }

    public class BookingRequestItemViewModel : ViewModelBase
    {
        private readonly SharedRoomBookingRequestDTO _dto;
        private readonly InspectBuildingsViewModel _parent;

        public BookingRequestItemViewModel(SharedRoomBookingRequestDTO dto, InspectBuildingsViewModel parent)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));

            ProccessRequestCommand = new RelayCommand(param => _parent.ProccessRequest(this), param => SelectedWindow != null);
            RejectCommand = new RelayCommand(_ => _parent.RejectRequest(this));
        }

        public long Id => _dto.Id;
        public string Name => _dto.Name;
        public string Status
        {
            get => _dto.Status;
            set
            {
                if (_dto.Status != value)
                {
                    _dto.Status = value;
                    OnPropertyChanged();
                }
            }
        }
        public long RoomId => _dto.RoomId;
        public string RoomType => _dto.RoomType;
        public string RequesterName => _dto.RequesterName;
        public string RequesterSurname => _dto.RequesterSurname;
        public string StartDate => _dto.StartDate;
        public string EndDate => _dto.EndDate;
        public ObservableCollection<AvailableWindow> AvailableBookingDates => _parent.LoadAvailableBookingDatesForRequest(this);

        private AvailableWindow? _selectedWindow;
        public AvailableWindow? SelectedWindow
        {
            get => _selectedWindow;
            set { _selectedWindow = value; OnPropertyChanged(); }
        }

        public ICommand RejectCommand { get; }
        public ICommand ProccessRequestCommand { get; }
    }

    public class FloorDisplayItem
    {
        public int FloorNumber { get; set; }
        public ObservableCollection<ApartmentDisplayItem> Apartments { get; set; }
    }

    public class AvailableWindow
    {
        public DateOnly StartDate { get; }
        public DateOnly EndDate { get; }
        public string RoomType { get; }

        public AvailableWindow(DateOnly startDate, DateOnly endDate, string roomType)
        {
            StartDate = startDate;
            EndDate = endDate;
            RoomType = roomType;
        }

        public string DisplayText => RoomType == "OneDay"
            ? StartDate.ToString("dd.MM.yyyy.")
            : $"{StartDate:dd.MM.yyyy.} - {EndDate:dd.MM.yyyy.}";
    }

    public class ApartmentDisplayItem
    {
        public int Number { get; set; }
        public bool IsOccupied { get; set; }
    }

}