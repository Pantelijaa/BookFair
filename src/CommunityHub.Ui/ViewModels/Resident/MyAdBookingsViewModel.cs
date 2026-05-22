using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// ViewModel za MyAdBookingsWindow.
    /// Spec 2.4: "Za svaki oglas može videti listu zauzetih termina i koji
    ///            oglasi su vezani za te termine."
    /// </summary>
    public class MyAdBookingsViewModel : ViewModelBase
    {
        public string PageTitle { get; }

        public ObservableCollection<BookedTimeslotDto> BookedTimeslots { get; } = new();

        private bool _hasNoBookings;
        public bool HasNoBookings
        {
            get => _hasNoBookings;
            private set => SetProperty(ref _hasNoBookings, value);
        }

        public MyAdBookingsViewModel(IAdvertisementService adService,
                                     long myAdId,
                                     string adDescription)
        {
            PageTitle = $"Zauzeti termini – {adDescription}";
            LoadBookings(adService, myAdId);
        }

        private void LoadBookings(IAdvertisementService adService, long myAdId)
        {
            try
            {
                var bookings = adService.GetBookedTimeslotsForMyAd(myAdId);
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
}