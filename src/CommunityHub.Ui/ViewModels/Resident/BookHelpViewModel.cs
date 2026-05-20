using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Resident.Windows;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident;
/// Spec 2.4:
///   Korak A – "Stanar može odabrati oglas koji nudi/traži pomoć
///              sa podudarnim kategorijama i opsezima datuma."
///   Korak B – "Za odabrani oglas se prikazuju njegovi slobodni termini."
///   Potvrda – "Stanar bira jedan ili više termina, čime se beleži
///              da je termin zauzet."
///
/// myAdId dolazi iz NavigationParameters (singleton).
/// </summary>
public class BookHelpViewModel : ViewModelBase
{
    private readonly IAdvertisementService _adService;
    private readonly long _myAdId;

    // Korak A lista podudarnih 

    public ObservableCollection<AdvertisementDto> MatchingAds { get; } = new();

    private AdvertisementDto? _selectedMatchingAd;
    public AdvertisementDto? SelectedMatchingAd
    {
        get => _selectedMatchingAd;
        set
        {
            SetProperty(ref _selectedMatchingAd, value);
            // Ažurira CanExecute dugmeta "Odaberi oglas"
            CommandManager.InvalidateRequerySuggested();
        }
    }

    // Korak B termini 

    public ObservableCollection<TimeslotCheckItem> Timeslots { get; } = new();

    

    private bool _isOnTimeslotsStep;
    public bool IsOnTimeslotsStep
    {
        get => _isOnTimeslotsStep;
        private set => SetProperty(ref _isOnTimeslotsStep, value);
    }

    // Inverz za DataTrigger u XAML-u
    public bool IsOnMatchingStep => !IsOnTimeslotsStep;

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

    private bool _hasNoMatchingAds;
    public bool HasNoMatchingAds
    {
        get => _hasNoMatchingAds;
        private set => SetProperty(ref _hasNoMatchingAds, value);
    }

    private bool _hasNoTimeslots;
    public bool HasNoTimeslots
    {
        get => _hasNoTimeslots;
        private set => SetProperty(ref _hasNoTimeslots, value);
    }

    // U koraku A: prelazi na korak B. U koraku B: zakazuje termine
    public ICommand ConfirmCommand { get; }

    //Vraća sa koraka B na korak A
    public ICommand BackCommand { get; }

    /// <summary>Navigira nazad na AdvertisementBoardPage.</summary>
    public ICommand CancelCommand { get; }

    public event Action? NavigateBack;

    // konstr

    public BookHelpViewModel(IAdvertisementService adService,
                              NavigationParameters navParams)
    {
        _adService = adService;
        _myAdId = navParams.AdvertisementId;

        ConfirmCommand = new RelayCommand(
            _ => OnConfirm(),
            _ => (!IsOnTimeslotsStep && SelectedMatchingAd != null)
                 || IsOnTimeslotsStep);

        BackCommand = new RelayCommand(_ => GoBackToMatchingStep(),
                                         _ => IsOnTimeslotsStep);
        CancelCommand = new RelayCommand(_ => NavigateBack?.Invoke());

        LoadMatchingAds();
    }

    // Privatne metode 

    /// Učitava podudarajuće oglase.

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

    /// <summary>
    /// Učitava slobodne termine u preseku opsega oba oglasa.
    /// Spec 2.4: "termin mora biti u opsegu datuma koji je stanar naveo"
    /// </summary>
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

        IsOnTimeslotsStep = true;
        OnPropertyChanged(nameof(IsOnMatchingStep)); // ažurira inverz

        Title = "Odaberi slobodne termine";
        Subtitle = $"Oglas: {SelectedMatchingAd.Description}";

        LoadTimeslots(SelectedMatchingAd.Id);
    }

    private void GoBackToMatchingStep()
    {
        IsOnTimeslotsStep = false;
        OnPropertyChanged(nameof(IsOnMatchingStep));

        Title = "Odaberi podudarni oglas";
        Subtitle = "Prikazani su aktivni oglasi iste kategorije i preklapajućeg opsega datuma.";
    }

    /// <summary>
    /// Zauzima odabrane termine.
    /// Spec 2.4: "čime se beleži da je termin zauzet i drugim
    ///            stanarima neće biti prikazan kao slobodan."
    /// </summary>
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
            _adService.BookTimeslots(selectedIds, _myAdId);
            MessageBox.Show($"Uspešno zakazano {selectedIds.Count} termin(a)!",
                            "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigateBack?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri zakazivanju: {ex.Message}",
                            "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

}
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
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}