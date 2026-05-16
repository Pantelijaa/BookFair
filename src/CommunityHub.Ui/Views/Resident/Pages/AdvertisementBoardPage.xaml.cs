using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    // Spec 2.3: Oglasna tabla – prikaz aktivnih oglasa za odabranu zgradu.
    // Spec 2.4: Otvaranje prozora za zakazivanje pomoći.
    public partial class AdvertisementBoardPage : Page
    {
        private readonly AdvertisementBoardViewModel _viewModel;

        public AdvertisementBoardPage(AdvertisementBoardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.OpenCreateAdRequested += OpenCreateAdWindow;
            _viewModel.OpenScheduleHelpRequested += OpenScheduleHelpWindow;
        }

        // Spec 2.3: Otvara prozor za kreiranje novog oglasa
        private void OpenCreateAdWindow(long buildingId)
        {
            var service = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();

            var window = new Windows.CreateAdvertisementWindow(service, session, buildingId)
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = window.ShowDialog();
            if (result == true)
                _viewModel.RefreshAds();
        }

        // Spec 2.4: Otvara prozor za zakazivanje pomoći (biranje slobodnih termina podudarnog oglasa)
        private void OpenScheduleHelpWindow(AdvertisementItemViewModel sourceAd)
        {
            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();

            // Da bi stanar mogao zakazati pomoć, mora i sam imati oglas suprotnog tipa
            // sourceAd je oglas na koji se kliklo; bookerAdId se traži od korisnika
            var matching = _viewModel.GetMatchingAdsForItem(sourceAd);
            if (!matching.Any())
            {
                MessageBox.Show(
                    "Nemate oglas koji odgovara ovom terminu. Kreirajte oglas suprotnog tipa.",
                    "Nema podudarnih oglasa", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var viewModel = new ScheduleHelpViewModel(adService, session, sourceAd, matching);
            var window = new Windows.ScheduleHelpWindow(viewModel)
            {
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }
    }
}