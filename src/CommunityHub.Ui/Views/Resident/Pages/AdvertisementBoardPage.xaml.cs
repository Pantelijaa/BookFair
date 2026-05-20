using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using CommunityHub.Ui.Views.Resident.Windows;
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
        public AdvertisementBoardPage(long userId)
        {
            InitializeComponent();
            var advertisementService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();
            var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();
            var viewModel = new AdvertisementBoardViewModel(advertisementService,membershipService,userId);
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.OpenCreateAdRequested += OpenCreateAdWindow;
            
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

       
        /// <summary>
        /// Otvara BookHelpWindow za sopstveni oglas (spec 2.4).
        /// Tag dugmeta je AdvertisementItemViewModel reda.
        /// Spec: "Stanar koji je zatražio/ponudio pomoć može odabrati oglas
        ///        koji nudi/traži pomoć sa podudarnim kategorijama."
        /// </summary>
        private void BookHelpButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: AdvertisementItemViewModel item }) return;

            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var window = new BookHelpWindow(adService, item.Id)
            {
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }

        /// <summary>
        /// Otvara MyAdBookingsWindow za sopstveni oglas (spec 2.4).
        /// Spec: "Za svaki oglas može videti listu zauzetih termina i koji
        ///        oglasi su vezani za te termine."
        /// </summary>
        private void MyAdBookingsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: AdvertisementItemViewModel item }) return;

            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var window = new MyAdBookingsWindow(adService, item.Id, item.Description)
            {
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }
    }
}