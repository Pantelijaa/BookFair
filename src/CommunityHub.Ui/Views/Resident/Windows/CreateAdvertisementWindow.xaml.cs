using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using System.Windows;

namespace CommunityHub.Ui.Views.Resident.Windows
{
    // Spec 2.3: Kreiranje oglasa na oglasnoj tabli.
    // Nakon kreiranja, sistem automatski pretražuje podudarajuće oglase i prikazuje ih stanaru
    // Code-behind samo inicijalizuje VM, vezuje DataContext i sluša event da zatvori prozor.
    public partial class CreateAdvertisementWindow : Window
    {
        private readonly CreateAdvertisementViewModel _viewModel;

        public CreateAdvertisementWindow(IAdvertisementService advertisementService,
            ICurrentUserSession session, long buildingId)
        {
            InitializeComponent();

            var navParams = new NavigationParameters { BuildingId = buildingId };
            _viewModel = new CreateAdvertisementViewModel(advertisementService, session, navParams);
            DataContext = _viewModel;

            _viewModel.CreatedSuccessfully += OnCreatedSuccessfully;
            _viewModel.Cancelled += () => DialogResult = false;
        }

        private void OnCreatedSuccessfully(int matchCount)
        {
            string message = matchCount > 0
                ? $"Oglas je kreiran!\n\nPronadjeno {matchCount} podudarnih oglasa u ovoj zgradi. " +
                  $"Možete zakazati pomoć klikom na 'Zakaži pomoć'."
                : "Oglas je kreiran!\nTrenutno nema podudarnih oglasa u ovoj zgradi.";

            MessageBox.Show(message, "Oglas kreiran", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
    }
}