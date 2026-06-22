using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Manager.Pages;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AddSharedRoomViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly ISharedRoomService _sharedRoomService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly INavigationService _navigationService;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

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
                UpdateFloors();
            }
        }

        private ObservableCollection<FloorDto> _floors = new ObservableCollection<FloorDto>();
        public ObservableCollection<FloorDto> Floors
        {
            get => _floors;
            set { SetProperty(ref _floors, value); }
        }

        private FloorDto _selectedFloor;
        public FloorDto SelectedFloor
        {
            get => _selectedFloor;
            set { SetProperty(ref _selectedFloor, value); }
        }

        private string _roomName;
        public string RoomName
        {
            get => _roomName;
            set { SetProperty(ref _roomName, value); }
        }

        private string _roomDescription;
        public string RoomDescription
        {
            get => _roomDescription;
            set { SetProperty(ref _roomDescription, value); }
        }

        private bool _isSingleDayRent;
        public bool IsSingleDayRent
        {
            get => _isSingleDayRent;
            set { SetProperty(ref _isSingleDayRent, value); }
        }

        private bool _isMultiDayRent;
        public bool IsMultiDayRent
        {
            get => _isMultiDayRent;
            set { SetProperty(ref _isMultiDayRent, value); }
        }

        public ICommand AddCommand { get; }
        public ICommand CancelCommand { get; }

        public AddSharedRoomViewModel(
            IBuildingService buildingService,
            ISharedRoomService sharedRoomService, 
            ICurrentUserSession currentUserSession, 
            INavigationService navigationService,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _buildingService = buildingService;
            _sharedRoomService = sharedRoomService;
            _currentUserSession = currentUserSession;
            _navigationService = navigationService;
            _popupService = popupService;
            _translationService = translationService;
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
            AddCommand = new RelayCommand(_ => AddSharedRoom(), _ => ValidateInput());
            CancelCommand = new RelayCommand(_ => NavigateToInspectBuilding());
        }

        private void UpdateFloors()
        {
            Floors.Clear();
            if (_selectedBuilding != null)
            {
                List<FloorDto> floorsList = _buildingService.GetAllFloorsInBuilding(_selectedBuilding.Id);
                Floors = new ObservableCollection<FloorDto>(floorsList);
            }
        }

        private bool ValidateInput()
        {
            return !string.IsNullOrWhiteSpace(RoomName) &&
                   !string.IsNullOrWhiteSpace(RoomDescription) &&
                   SelectedBuilding != null &&
                   SelectedFloor != null &&
                   (IsSingleDayRent || IsMultiDayRent);
        }

        private void AddSharedRoom()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmAddSharedRoomMessage"],
                _translationService["ConfirmAddSharedRoomTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["AddSharedRoomCancelledMessage"], kind: ToastKind.Info);
                return;
            }

            RegisterSharedRoomDto dto = new RegisterSharedRoomDto()
            {
                Name = _roomName,
                Description = _roomDescription,
                FloorId = _selectedFloor.Id,
                FloorNumber = _selectedFloor.Number,
                BuildingId = _selectedBuilding.Id,
                RentType = IsSingleDayRent ? "OneDay" : IsMultiDayRent ? "MultipleDays" : "Unknown"
            };

            _sharedRoomService.Register(dto);
            _popupService.ShowToast(_translationService["AddSharedRoomSuccessMessage"], kind: ToastKind.Success);
            NavigateToInspectBuilding();
        }

        private void NavigateToInspectBuilding()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmCancelAddSharedRoomMessage"],
                _translationService["ConfirmCancelAddSharedRoomTitle"]);

            if (!confirmed)
                return;

            if (_selectedBuilding != null)
            {
                _popupService.ShowToast(_translationService["AddSharedRoomCancelledMessage"], kind: ToastKind.Info);
                _navigationService.NavigateToWithData<InspectBuildingsPage, long>(
                    (page, id) => page.InitializeData(id),
                    _selectedBuilding.Id
                );
            }
        }
    }
}
