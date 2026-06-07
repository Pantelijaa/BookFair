using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// ViewModel za BookHelpWindow – jedina implementacija logike 2.4.
    ///
    /// Dvostepeni tok:
    ///   Korak A – prikazuje podudarajuće oglase (suprotni tip, ista kategorija,
    ///             preklapajući opseg datuma). Spec 2.4.
    ///   Korak B – za odabrani oglas prikazuje slobodne termine U PRESEKU
    ///             opsega datuma oba oglasa. Spec 2.4.
    ///   Potvrda  – beleži odabrane termine kao zauzete. Spec 2.4.
    ///
    /// Koristi: BookingCompleted event da obavijesti prozor da zatvori.
    /// </summary>
    public class BookHelpViewModel : ViewModelBase
    {
        private readonly IAdvertisementService _adService;
        private readonly long _myAdId;

        // ── Korak A ───────────────────────────────────────────────────────────

        public ObservableCollection<AdvertisementDto> MatchingAds { get; } = new();

        private AdvertisementDto? _selectedMatchingAd;
        public AdvertisementDto? SelectedMatchingAd
        {
            get => _selectedMatchingAd;
            set
            {
                SetProperty(ref _selectedMatchingAd, value);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool _hasNoMatchingAds;
        public bool HasNoMatchingAds
        {
            get => _hasNoMatchingAds;
            private set => SetProperty(ref _hasNoMatchingAds, value);
        }

        // ── Korak B ───────────────────────────────────────────────────────────

        public ObservableCollection<TimeslotCheckItem> Timeslots { get; } = new();

        private bool _hasNoTimeslots;
        public bool HasNoTimeslots
        {
            get => _hasNoTimeslots;
            private set => SetProperty(ref _hasNoTimeslots, value);
        }

        public void JumpToTimeslots(long targetAdId)
        {
            // Pronađi oglas u listi matching oglasa (ako postoji)
            var targetAd = MatchingAds.FirstOrDefault(a => a.Id == targetAdId);

            if (targetAd != null)
            {
                // Selektuj oglas kao da ga je korisnik ručno odabrao
                SelectedMatchingAd = targetAd;
            }
            else
            {
                // Oglas možda nije u listi (arhiviran, ili GetMatchingForAd() ga nije vratio)
                // Ipak možemo učitati timeslotove direktno
                SelectedMatchingAd = new AdvertisementDto { Id = targetAdId };
            }

            // Spec 2.6: Idemo direktno na korak B — prikaz slobodnih termina
            Title = "Odaberi slobodne termine";
            Subtitle = targetAd != null
                ? $"Oglas: {targetAd.Description}"
                : "Slobodni termini matching oglasa";
            IsOnTimeslotsStep = true;
            LoadTimeslots(targetAdId);
        }  

        // ── Navigacija između koraka ───────────────────────────────────────────

        private bool _isOnTimeslotsStep;
        public bool IsOnTimeslotsStep
        {
            get => _isOnTimeslotsStep;
            private set
            {
                SetProperty(ref _isOnTimeslotsStep, value);
                OnPropertyChanged(nameof(IsOnMatchingStep));
            }
        }

        // Inverz za DataTrigger u XAML-u
        public bool IsOnMatchingStep => !IsOnTimeslotsStep;

        // ── Naslovi (menjaju se između koraka) ────────────────────────────────

        private string _title = "Odaberi podudarni oglas";
        public string Title
        {
            get => _title;
            private set => SetProperty(ref _title, value);
        }

        private string _subtitle = "Prikazani su aktivni oglasi iste kategorije i preklapajućeg opsega datuma.";
        public string Subtitle
        {
            get => _subtitle;
            private set => SetProperty(ref _subtitle, value);
        }

        // ── Komande ───────────────────────────────────────────────────────────

        /// <summary>
        /// U koraku A: prelazi na korak B (aktivno kad je oglas selektovan).
        /// U koraku B: zakazuje odabrane termine (uvijek aktivan).
        /// </summary>
        public ICommand ConfirmCommand { get; }

        /// <summary>Vraća se na korak A (aktivan samo u koraku B).</summary>
        public ICommand BackCommand { get; }

        /// <summary>Zatvara prozor bez zakazivanja.</summary>
        public ICommand CancelCommand { get; }

        /// <summary>Raisuje se kada je zakazivanje uspješno – prozor treba zatvoriti.</summary>
        public event Action? BookingCompleted;

        // ── Konstruktor ───────────────────────────────────────────────────────

        public BookHelpViewModel(IAdvertisementService adService, long myAdId)
        {
            _adService = adService;
            _myAdId = myAdId;

            ConfirmCommand = new RelayCommand(
                _ => OnConfirm(),
                _ => IsOnTimeslotsStep || SelectedMatchingAd != null);

            BackCommand = new RelayCommand(
                _ => GoBackToMatchingStep(),
                _ => IsOnTimeslotsStep);

            CancelCommand = new RelayCommand(_ => BookingCompleted?.Invoke());

            LoadMatchingAds();
        }

        // ── Privatne metode ───────────────────────────────────────────────────

        private void LoadMatchingAds()
        {
            try
            {
                var ads = _adService.GetMatchingForAd(_myAdId);
                MatchingAds.Clear();
                foreach (var ad in ads)
                    MatchingAds.Add(ad);

                HasNoMatchingAds = MatchingAds.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju oglasa: {ex.Message}",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTimeslots(long targetAdId)
        {
            try
            {
                var slots = _adService.GetAvailableTimeSlotsForMatchingAd(targetAdId, _myAdId);
                Timeslots.Clear();
                foreach (var s in slots)
                    Timeslots.Add(new TimeslotCheckItem(s));

                HasNoTimeslots = Timeslots.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju termina: {ex.Message}",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnConfirm()
        {
            if (!IsOnTimeslotsStep)
                GoToTimeslotsStep();
            else
                BookSelectedTimeslots();
        }

        private void GoToTimeslotsStep()
        {
            if (SelectedMatchingAd == null) return;

            Title = "Odaberi slobodne termine";
            Subtitle = $"Oglas: {SelectedMatchingAd.Description}";
            IsOnTimeslotsStep = true;

            LoadTimeslots(SelectedMatchingAd.Id);
        }

        private void GoBackToMatchingStep()
        {
            Title = "Odaberi podudarni oglas";
            Subtitle = "Prikazani su aktivni oglasi iste kategorije i preklapajućeg opsega datuma.";
            IsOnTimeslotsStep = false;
        }

        private void BookSelectedTimeslots()
        {
            var selectedIds = Timeslots
                .Where(t => t.IsSelected)
                .Select(t => t.Id)
                .ToList();

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Označite bar jedan termin.", "Upozorenje",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _adService.BookTimeslots(selectedIds, _myAdId, SelectedMatchingAd.Id);
                MessageBox.Show($"Uspješno zakazano {selectedIds.Count} termin(a)!",
                                "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
                BookingCompleted?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri zakazivanju: {ex.Message}",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    /// <summary>
    /// Wrapper oko TimeSlotDto koji dodaje IsSelected za CheckBox binding.
    /// Jedina definicija ove klase u projektu – koristi je BookHelpWindow.xaml.
    /// </summary>
    public class TimeslotCheckItem : INotifyPropertyChanged
    {
        private bool _isSelected;

        public TimeslotCheckItem(TimeSlotDto dto)
        {
            Id = dto.Id;
            DateLabel = DateOnly.Parse(dto.Date).ToString("dd.MM.yyyy.");
            TimeRange = $"{dto.StartTime} – {dto.EndTime}";
        }

        public long Id { get; }
        public string DateLabel { get; }
        public string TimeRange { get; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}