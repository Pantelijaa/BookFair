using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// Spec 2.5: "Stanar može pregledati svoje zahtjeve (prostorija, tip, opseg, status).
    /// Može otkazati zahtjeve dok su 'na čekanju' ili 'na čekanju – promena termina'.
    /// Ako je status 'na čekanju – promena termina', može prihvatiti promenu termina."
    /// </summary>
    public class MySharedRoomRequestsViewModel : ViewModelBase
    {
        private readonly ISharedRoomBookingRequestService _requestService;
        private readonly long _residentId;

        // ── Lista zahtjeva ────────────────────────────────────────────────
        // Spec 2.5: "Stanar može pregledati svoje zahtjeve"
        public ObservableCollection<ResidentBookingRequestDto> Requests { get; } = new();

        private ResidentBookingRequestDto? _selectedRequest;
        public ResidentBookingRequestDto? SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                SetProperty(ref _selectedRequest, value);
                OnPropertyChanged(nameof(IsDateChangePanelVisible));
                OnPropertyChanged(nameof(DateChangeInfo));
            }
        }

        // Spec 2.5: "stanar može pregledati opseg koji je zadat" – panel je vidljiv
        // samo kad je selektovani zahtjev u statusu DateChange
        public bool IsDateChangePanelVisible =>
            SelectedRequest?.Status == "DateChange";

        // Tekst koji pokazuje stanaru koji novi termin je manager predložio,
        // kako bi stanar mogao da odluči da li da ga prihvati
        public string DateChangeInfo =>
            SelectedRequest?.Status == "DateChange"
                ? $"Manager je predložio novi termin: od {SelectedRequest.StartDate} do {SelectedRequest.EndDate}"
                : string.Empty;

        private bool _hasNoRequests;
        public bool HasNoRequests
        {
            get => _hasNoRequests;
            set => SetProperty(ref _hasNoRequests, value);
        }

        // ── Komande ───────────────────────────────────────────────────────

        /// <summary>
        /// Spec 2.5: "Stanar može otkazati zahtjeve dok su 'na čekanju'
        /// ili 'na čekanju – promena termina'."
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Spec 2.5: "Ukoliko je status 'na čekanju – promena termina',
        /// stanar može prihvatiti promenu termina."
        /// </summary>
        public ICommand AcceptDateChangeCommand { get; }

        public ICommand RefreshCommand { get; }

        public MySharedRoomRequestsViewModel(
            ISharedRoomBookingRequestService requestService,
            long residentId)
        {
            _requestService = requestService;
            _residentId = residentId;

            CancelCommand = new RelayCommand(
                _ => CancelRequest(),
                _ => SelectedRequest?.CanCancel == true);

            AcceptDateChangeCommand = new RelayCommand(
                _ => AcceptDateChange(),
                _ => SelectedRequest?.CanAcceptDateChange == true);

            RefreshCommand = new RelayCommand(_ => LoadRequests());

            LoadRequests();
        }

        // ── Privatne metode ───────────────────────────────────────────────

        public void LoadRequests()
        {
            // Spec 2.5: dohvata sve zahtjeve stanara (sve statuse)
            var list = _requestService.GetAllByResident(_residentId);
            Requests.Clear();
            foreach (var r in list)
                Requests.Add(r);

            HasNoRequests = Requests.Count == 0;
        }

        private void CancelRequest()
        {
            if (SelectedRequest == null) return;

            var confirm = MessageBox.Show(
                "Da li ste sigurni da želite otkazati ovaj zahtjev?",
                "Potvrda otkazivanja",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                // Spec 2.5: otkazivanje briše zahtjev iz sistema
                _requestService.Cancel(SelectedRequest.Id);
                LoadRequests();
                MessageBox.Show("Zahtjev je otkazan.", "Uspjeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AcceptDateChange()
        {
            if (SelectedRequest == null) return;

            try
            {
                // Spec 2.5: "stanar prihvata promenu termina – status se vraća na 'na čekanju'"
                _requestService.AcceptDateChange(SelectedRequest.Id);
                LoadRequests();
                MessageBox.Show("Promena termina je prihvaćena. Zahtjev je ponovo na čekanju.",
                    "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
