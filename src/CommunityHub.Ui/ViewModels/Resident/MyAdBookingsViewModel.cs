using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident;

/// <summary>
/// ViewModel za MyAdBookingsPage.
///
/// Spec 2.4: "Za svaki oglas može videti listu zauzetih termina i koji
///            oglasi su vezani za te termine. Stanar A otvara oglas i
///            vidi da je jedan termin rezervisao stanar B i vidi oglas
///            koji je stanar B napravio."
///
/// AdvertisementId i AdvertisementDescription dolaze iz NavigationParameters.
/// </summary>
public class MyAdBookingsViewModel : ViewModelBase
{
    private readonly IAdvertisementService _adService;
    private readonly long _myAdId;

    public string PageTitle { get; }

    public ObservableCollection<BookedTimeslotDto> BookedTimeslots { get; } = new();

    private bool _hasNoBookings;
    public bool HasNoBookings
    {
        get => _hasNoBookings;
        private set => SetProperty(ref _hasNoBookings, value);
    }

    public ICommand CloseCommand { get; }

    public event Action? NavigateBack;

    public MyAdBookingsViewModel(IAdvertisementService adService,
                                  NavigationParameters navParams)
    {
        _adService = adService;
        _myAdId = navParams.AdvertisementId;

        PageTitle = $"Zauzeti termini – {navParams.AdvertisementDescription}";
        CloseCommand = new RelayCommand(_ => NavigateBack?.Invoke());

        LoadBookings();
    }

    private void LoadBookings()
    {
        try
        {
            var bookings = _adService.GetBookedTimeslotsForMyAd(_myAdId);
            BookedTimeslots.Clear();
            foreach (var b in bookings)
                BookedTimeslots.Add(b);

            HasNoBookings = BookedTimeslots.Count == 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju: {ex.Message}",
                            "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}