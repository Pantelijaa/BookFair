using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using CommunityHub.Ui.Views.Resident.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    /// <summary>
    /// Spec 2.3: Oglasna tabla – prikaz aktivnih oglasa za odabranu zgradu.
    /// Spec 2.4: Zakazivanje pomoći i pregled zauzetih termina.
    ///
    /// Konstruktor prima userId koji se čita u App.xaml.cs nakon prijave.
    /// Sva logika je u AdvertisementBoardViewModel; code-behind samo
    /// otvara dijalog prozore i prosljeđuje rezultate nazad ViewModelu.
    /// </summary>
    public partial class AdvertisementBoardPage : Page
    {
        private readonly AdvertisementBoardViewModel _viewModel;

        public AdvertisementBoardPage(long userId)
        {
            InitializeComponent();

            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();

            _viewModel = new AdvertisementBoardViewModel(adService, membershipService, userId);
            DataContext = _viewModel;

            _viewModel.OpenCreateAdRequested += OpenCreateAdWindow;

            // Re-apply active category filter whenever the building changes and ads are reloaded
            _viewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(AdvertisementBoardViewModel.SelectedBuilding))
                    ApplyFilter();
            };
        }

        // Category filter – applied client-side on the bound Ads collection
        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => ApplyFilter();

        private void ApplyCategoryFilter_Click(object sender, RoutedEventArgs e)
            => ApplyFilter();

        private void ApplyFilter()
        {
            if (_viewModel == null) return;
            
            string tag = (CategoryFilterComboBox?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";

            if (string.IsNullOrEmpty(tag))
            {
                AdsItemsControl.ItemsSource = _viewModel.Ads;
            }
            else
            {
                AdsItemsControl.ItemsSource = _viewModel.Ads
                    .Where(a => string.Equals(a.Category, tag, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        // Kreiranje oglasa 

        private void OpenCreateAdWindow(long buildingId)
        {
            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();

            var window = new CreateAdvertisementWindow(adService, session, buildingId)
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true)
            {
                _viewModel.RefreshAds();
                ApplyFilter(); // re-apply category filter after refresh
            }
        }

        // Zakazivanje pomoći 

        /// <summary>
        /// Klik na "Zakaži pomoć" dugme sopstvenog oglasa.
        /// Tag dugmeta = AdvertisementItemViewModel tog reda.
        /// Otvara BookHelpWindow s ID-em sopstvenog oglasa kao polaznom tačkom.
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
        /// Klik na "Zauzeti" dugme sopstvenog oglasa.
        /// Otvara MyAdBookingsWindow sa listom zauzetih termina i info o rezervantima.
        /// Spec 2.4: "Za svaki oglas može videti listu zauzetih termina i koji
        ///            oglasi su vezani za te termine."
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