using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// Spec 2.5: "Stanar zgrade može da pregleda osnovne informacije o zajedničkim
    /// prostorijama zgrade (naziv, opis, sprat, da li se iznajmljuje na 1 ili više dana).
    /// Stanar može da odabere zajedničku prostoriju i zatraži iznajmljivanje."
    /// Kreiranje zahtjeva je premješteno u BookSharedRoomViewModel / BookSharedRoomPage.
    /// </summary>
    public class SharedRoomsViewModel : ViewModelBase
    {
        private readonly ISharedRoomService _roomService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _residentId;

        public long UserId => _residentId;

        // ── Zgrade kojih je stanar član (ComboBox) ────────────────────────
        public ObservableCollection<ResidentMembershipDto> Buildings { get; } = new();

        private ResidentMembershipDto? _selectedBuilding;
        public ResidentMembershipDto? SelectedBuilding
        {
            get => _selectedBuilding;
            set
            {
                if (SetProperty(ref _selectedBuilding, value) && value != null)
                    LoadRooms(value.BuildingId);
            }
        }

        // ── Lista prostorija odabrane zgrade ──────────────────────────────
        public ObservableCollection<SharedRoomDto> Rooms { get; } = new();

        private bool _hasNoRooms;
        public bool HasNoRooms
        {
            get => _hasNoRooms;
            set => SetProperty(ref _hasNoRooms, value);
        }

        public SharedRoomsViewModel(
            ISharedRoomService roomService,
            IBuildingMembershipService membershipService,
            long residentId)
        {
            _roomService = roomService;
            _membershipService = membershipService;
            _residentId = residentId;

            LoadBuildings();
        }

        // ── Privatne metode ───────────────────────────────────────────────

        private void LoadBuildings()
        {
            var memberships = _membershipService.GetMembershipsByResident(_residentId);
            Buildings.Clear();
            foreach (var m in memberships)
                Buildings.Add(m);

            if (Buildings.Count > 0)
                SelectedBuilding = Buildings[0];
        }

        private void LoadRooms(long buildingId)
        {
            var rooms = _roomService.GetAllInBuilding(buildingId);
            Rooms.Clear();
            foreach (var r in rooms)
                Rooms.Add(r);

            HasNoRooms = Rooms.Count == 0;
        }
    }
}