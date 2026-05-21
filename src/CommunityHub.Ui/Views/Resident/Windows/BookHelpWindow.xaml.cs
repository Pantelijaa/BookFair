using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using System.Windows;

namespace CommunityHub.Ui.Views.Resident.Windows
{   
    public partial class BookHelpWindow : Window
    {
        private readonly BookHelpViewModel _viewModel;

        public BookHelpWindow(IAdvertisementService adService, long myAdId)
        {
            InitializeComponent();

            _viewModel = new BookHelpViewModel(adService, myAdId);
            DataContext = _viewModel;

            // Zatvaramo prozor kada ViewModel signalizira da je zakazivanje završeno ili da je korisnik odustao.
            _viewModel.BookingCompleted += () => DialogResult = true;
        }
    }
}
