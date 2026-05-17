using CommunityHub.Application.API.Public;
using System.Windows;

namespace CommunityHub.Ui.Views.Resident.Windows
{
    public partial class MyAdBookingsWindow : Window
    {
        public MyAdBookingsWindow(IAdvertisementService adService,
                                   long myAdId,
                                   string myAdDescription)
        {
            InitializeComponent();

            TxtAdDescription.Text = $"Oglas: {myAdDescription}";

            LoadBookings(adService, myAdId);
        }

        /// <summary>
        /// Učitava zauzete termine. Svaki BookedTimeslotDto sadrži:
        ///   datum i vreme termina
        ///   opis oglasa koji je rezervisao termin
        ///   ime stanara koji je vlasnik tog oglasa
        /// </summary>
        private void LoadBookings(IAdvertisementService adService, long myAdId)
        {
            try
            {
                var bookings = adService.GetBookedTimeslotsForMyAd(myAdId);
                ListBookings.ItemsSource = bookings;

                TxtNoBookings.Visibility = bookings.Count == 0
                    ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju: {ex.Message}", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
             
    }
}