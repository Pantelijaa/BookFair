using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// Spec 2.5: "Stanar zgrade može da pregleda osnovne informacije o zajedničkim
    /// prostorijama zgrade (naziv, opis, sprat, da li se iznajmljuje na 1 ili više dana).
    /// Stanar može da odabere zajedničku prostoriju i zatraži iznajmljivanje."
    /// </summary>
    public class SharedRoomsViewModel : ViewModelBase
    {
        private readonly ISharedRoomService _roomService;
        private readonly ISharedRoomBookingRequestService _requestService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _residentId;

        // ── Zgrade kojih je stanar član (ComboBox) ────────────────────────
        // Spec 2.5: stanar vidi prostorije zgrade čiji je član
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
        // Spec 2.5: "naziv, opis, sprat, da li se iznajmljuje na 1 ili više dana"
        public ObservableCollection<SharedRoomDto> Rooms { get; } = new();

        private SharedRoomDto? _selectedRoom;
        public SharedRoomDto? SelectedRoom
        {
            get => _selectedRoom;
            set => SetProperty(ref _selectedRoom, value);
        }

        // ── Unos opsega datuma za zahtjev ─────────────────────────────────
        // Spec 2.5: "stanar navodi opseg datuma kada bi želio da iznajmi prostoriju"
        private DateTime _startDate = DateTime.Today.AddDays(1);
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        private DateTime _endDate = DateTime.Today.AddDays(1);
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        // ── Prazna lista poruka ───────────────────────────────────────────
        private bool _hasNoRooms;
        public bool HasNoRooms
        {
            get => _hasNoRooms;
            set => SetProperty(ref _hasNoRooms, value);
        }

        // ── Komande ───────────────────────────────────────────────────────
        // Spec 2.5: kreiranje zahtjeva za iznajmljivanje
        public ICommand SubmitRequestCommand { get; }

        public SharedRoomsViewModel(
            ISharedRoomService roomService,
            ISharedRoomBookingRequestService requestService,
            IBuildingMembershipService membershipService,
            long residentId)
        {
            _roomService = roomService;
            _requestService = requestService;
            _membershipService = membershipService;
            _residentId = residentId;

            SubmitRequestCommand = new RelayCommand(_ => SubmitRequest(), _ => CanSubmit());
            LoadBuildings();
        }

        // ── Privatne metode ───────────────────────────────────────────────

        private void LoadBuildings()
        {
            // Spec 2.5: stanar vidi prostorije samo zgrada čiji je član
            var memberships = _membershipService.GetMembershipsByResident(_residentId);
            Buildings.Clear();
            foreach (var m in memberships)
                Buildings.Add(m);

            if (Buildings.Count > 0)
                SelectedBuilding = Buildings[0];
        }

        private void LoadRooms(long buildingId)
        {
            // Spec 2.5: "pregleda osnovne informacije o zajedničkim prostorijama zgrade"
            var rooms = _roomService.GetAllInBuilding(buildingId);
            Rooms.Clear();
            foreach (var r in rooms)
                Rooms.Add(r);

            HasNoRooms = Rooms.Count == 0;
        }

        private bool CanSubmit()
        {
            // Spec 2.5: "datumi ne mogu biti u prošlosti"
            return SelectedRoom != null
                && SelectedBuilding != null
                && StartDate >= DateTime.Today
                && EndDate >= StartDate;
        }

        private void SubmitRequest()
        {
            if (!CanSubmit()) return;

            if (SelectedRoom!.RentType == "OneDay" && StartDate.Date != EndDate.Date)
            {
                MessageBox.Show(
                    "Ova prostorija se iznajmljuje samo na 1 dan.\nMolimo odaberite isti datum za početak i kraj.",
                    "Neispravni datumi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Spec 2.5: kreira zahtjev, servis odmah primjenjuje auto-logiku
                long newId = _requestService.CreateRequest(
                    sharedRoomId: GetSelectedRoomId(),
                    residentId: _residentId,
                    startDate: DateOnly.FromDateTime(StartDate),
                    endDate: DateOnly.FromDateTime(EndDate));

                MessageBox.Show(
                    "Zahtjev je uspješno kreiran! Možete ga pregledati u 'Moji zahtjevi za prostorije'.",
                    "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (ArgumentException ex)
            {
                // Spec 2.5: datumi ne smiju biti u prošlosti – domain baca ArgumentException
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri kreiranju zahtjeva: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Vraća Id odabrane prostorije direktno iz SharedRoomDto.Id
        private long GetSelectedRoomId()
        {
            // Spec 2.5: Id je sada dostupan direktno u DTO-u
            return SelectedRoom!.Id;
        }
    }
}
