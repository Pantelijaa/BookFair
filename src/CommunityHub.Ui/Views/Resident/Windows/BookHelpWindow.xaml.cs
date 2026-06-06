using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using System.Windows;

namespace CommunityHub.Ui.Views.Resident.Windows
{   
    public partial class BookHelpWindow : Window
    {
        // Public umjesto private — da NotificationsViewModel može pozvati ViewModel.JumpToTimeslots()
        public BookHelpViewModel ViewModel { get; }

        public BookHelpWindow(IAdvertisementService adService, long myAdId)
        {
            InitializeComponent();

            ViewModel = new BookHelpViewModel(adService, myAdId);
            DataContext = ViewModel;

            // Zatvaramo prozor kada ViewModel signalizira da je zakazivanje završeno ili da je korisnik odustao.
            ViewModel.BookingCompleted += () => DialogResult = true;
        }
    }
}
