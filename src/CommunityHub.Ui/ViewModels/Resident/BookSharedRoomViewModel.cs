using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// Spec 2.5: VM za stranicu "Zahtev za iznajmljivanje prostorije".
    /// Prima odabranu prostoriju i stanara, pruža unos datuma i slanje zahtjeva.
    /// </summary>
    public class BookSharedRoomViewModel : ViewModelBase
    {
        private readonly ISharedRoomBookingRequestService _requestService;
        private readonly long _residentId;

        // ── Podaci o prostoriji (read-only, prikazuju se u info boxu) ────────
        public SharedRoomDto Room { get; }

        public string RentTypeLabel => Room.RentType == "OneDay" ? "na 1 dan" : "na više dana";
        public string FloorLabel => Room.FloorNumber == 0 ? "Prizemlje" : $"{Room.FloorNumber}. sprat";

        // ── Unos datuma ───────────────────────────────────────────────────────
        private DateTime _startDate = DateTime.Today.AddDays(1);
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (SetProperty(ref _startDate, value) && value > EndDate)
                    EndDate = value;
            }
        }

        private DateTime _endDate = DateTime.Today.AddDays(1);
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        // ── Komande ───────────────────────────────────────────────────────────
        public ICommand SubmitRequestCommand { get; }

        // Poziva code-behind da navigira nazad
        public event Action? NavigateBack;

        // Poziva code-behind da navigira nazad nakon uspjeha
        public event Action? SubmitSucceeded;

        public BookSharedRoomViewModel(
            ISharedRoomBookingRequestService requestService,
            SharedRoomDto room,
            long residentId)
        {
            _requestService = requestService;
            Room = room;
            _residentId = residentId;

            SubmitRequestCommand = new RelayCommand(_ => SubmitRequest(), _ => CanSubmit());
        }

        // ── Privatne metode ───────────────────────────────────────────────────

        private bool CanSubmit()
        {
            return StartDate >= DateTime.Today && EndDate >= StartDate;
        }

        private void SubmitRequest()
        {
            if (!CanSubmit()) return;

            if (Room.RentType == "OneDay" && StartDate.Date != EndDate.Date)
            {
                MessageBox.Show(
                    "Ova prostorija se iznajmljuje samo na 1 dan.\nMolimo odaberite isti datum za početak i kraj.",
                    "Neispravni datumi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _requestService.CreateRequest(
                    sharedRoomId: Room.Id,
                    residentId: _residentId,
                    startDate: DateOnly.FromDateTime(StartDate),
                    endDate: DateOnly.FromDateTime(EndDate));

                MessageBox.Show(
                    "Zahtjev je uspješno kreiran! Možete ga pregledati u 'Moji zahtjevi za prostorije'.",
                    "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

                SubmitSucceeded?.Invoke();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri kreiranju zahtjeva: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}