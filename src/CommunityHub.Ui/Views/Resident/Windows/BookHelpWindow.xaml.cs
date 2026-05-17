using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Windows;

public partial class BookHelpWindow : Window
{
    private readonly IAdvertisementService _adService;
    private readonly long _myAdId;

    // Lokalni item ViewModel za termine (CheckBox binding)
    private readonly ObservableCollection<TimeslotCheckItem> _timeslotItems = new();

    private AdvertisementDto? _selectedMatchingAd;
    private bool _isOnTimeslotsStep = false;

    public BookHelpWindow(IAdvertisementService adService, long myAdId)
    {
        InitializeComponent();
        _adService = adService;
        _myAdId = myAdId;

        LoadMatchingAds();
    }

    // Korak A: učitaj podudarajuće oglase 

    /// <summary>
    /// Poziva GetMatchingForAd koji već postoji (spec 2.3 logika).
    /// U 2.4 koristimo isti metod – spec 2.4 kaže "podudarni kategorije i
    /// opsezi datuma" što je identična definicija.
    /// </summary>
    private void LoadMatchingAds()
    {
        try
        {
            var matches = _adService.GetMatchingForAd(_myAdId);
            ListMatchingAds.ItemsSource = matches;
            TxtNoMatching.Visibility = matches.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri učitavanju oglasa: {ex.Message}");
        }
    }

    // Kad korisnik klikne red u listi, aktivira dugme Dalje
    private void ListMatchingAds_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => BtnConfirm.IsEnabled = ListMatchingAds.SelectedItem != null;

    // Korak B: slobodni termini 

    /// <summary>
    /// Učitava slobodne termine u preseku opsega oba oglasa.
    /// Spec 2.4: "termin mora biti u opsegu datuma koji je stanar naveo"
    /// </summary>
    private void LoadTimeslots(long targetAdId)
    {
        try
        {
            var slots = _adService.GetAvailableTimeSlotsForMatchingAd(targetAdId, _myAdId);

            _timeslotItems.Clear();
            foreach (var s in slots)
                _timeslotItems.Add(new TimeslotCheckItem(s));

            ListTimeslots.ItemsSource = _timeslotItems;

            TxtNoTimeslots.Visibility = _timeslotItems.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri učitavanju termina: {ex.Message}");
        }
    }

    // Navigacija između koraka 

    private void BtnConfirm_Click(object sender, RoutedEventArgs e)
    {
        if (!_isOnTimeslotsStep)
            ProceedToTimeslotsStep();
        else
            ConfirmBooking();
    }

    private void ProceedToTimeslotsStep()
    {
        _selectedMatchingAd = ListMatchingAds.SelectedItem as AdvertisementDto;
        if (_selectedMatchingAd == null) return;

        // Prelaz na korak B: sakrij panel A, prikaži panel B
        PanelMatchingAds.Visibility = Visibility.Collapsed;
        PanelTimeslots.Visibility = Visibility.Visible;
        BtnBack.Visibility = Visibility.Visible;
        BtnConfirm.Content = "Zakaži odabrane termine";
        BtnConfirm.Background = new System.Windows.Media.SolidColorBrush(
                                          System.Windows.Media.Color.FromRgb(39, 174, 96));

        TxtTitle.Text = "Odaberi slobodne termine";
        TxtSubtitle.Text = $"Oglas: {_selectedMatchingAd.Description}";

        _isOnTimeslotsStep = true;
        LoadTimeslots(_selectedMatchingAd.Id);
    }

    private void BtnBack_Click(object sender, RoutedEventArgs e)
    {
        // Povratak na korak A
        PanelMatchingAds.Visibility = Visibility.Visible;
        PanelTimeslots.Visibility = Visibility.Collapsed;
        BtnBack.Visibility = Visibility.Collapsed;
        BtnConfirm.Content = "Odaberi oglas →";
        BtnConfirm.Background = new System.Windows.Media.SolidColorBrush(
                                          System.Windows.Media.Color.FromRgb(41, 128, 185));

        TxtTitle.Text = "Odaberi podudarni oglas";
        TxtSubtitle.Text = "Prikazani su aktivni oglasi iste kategorije i preklapajućeg opsega datuma.";

        _isOnTimeslotsStep = false;
    }

    // Potvrda zakazivanja 

    /// <summary>
    /// Zauzima selektovane termine.
    /// </summary>
    private void ConfirmBooking()
    {
        List<long> selectedIds = _timeslotItems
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
            DialogResult = true;
        }
        catch (Exception ex)
        {
            ShowError($"Greška pri zakazivanju: {ex.Message}");
        }
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
        => DialogResult = false;

    private static void ShowError(string message)
        => MessageBox.Show(message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
}

// Lokalni item ViewModel za CheckBox listu termina

/// <summary>
/// Wraper oko TimeSlotDto koji dodaje IsSelected za CheckBox binding.
/// Nije u posebnom fajlu jer se koristi samo ovde i vezan je za ovaj prozor.
/// </summary>
internal class TimeslotCheckItem : System.ComponentModel.INotifyPropertyChanged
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
                new System.ComponentModel.PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
}
