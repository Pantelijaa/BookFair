using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class DistrictSearchPage : Page
    {
        private readonly IDistrictService _districtService;
        private readonly ICitizenService _citizenService;
        private readonly IDistrictAccessRequestService _requestService;
        private readonly ICountryService _countryService;
        private readonly long _currentUserId;
        private long _currentCitizenId;

        private RegisterDistrictDto? _selectedDistrict;

        public DistrictSearchPage(
            IDistrictService districtService,
            ICitizenService citizenService,
            IDistrictAccessRequestService requestService,
            ICountryService countryService,
            long userId)
        {
            InitializeComponent();
            _districtService = districtService;
            _citizenService = citizenService;
            _requestService = requestService;
            _countryService = countryService;
            _currentUserId = userId;
            LoadInitialData();
        }

        private void LoadInitialData()
        {
            try
            {
                var countries = _countryService.GetAllWithCities();
                cmbCity.ItemsSource = countries
                    .Where(c => c.Cities != null)
                    .SelectMany(c => c.Cities!)
                    .ToList();

                var citizen = _citizenService.GetByUserId(_currentUserId);
                if (citizen != null) _currentCitizenId = citizen.Id;
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TryParseStreetNumber(out int? streetNumber)) return;
                string? name = string.IsNullOrWhiteSpace(txtName.Text) ? null : txtName.Text.Trim();
                string? street = string.IsNullOrWhiteSpace(txtStreet.Text) ? null : txtStreet.Text.Trim();
                long? cityId = cmbCity.SelectedItem is CityDto city ? city.Id : null;
                var results = _districtService.Search(name, street, streetNumber, cityId);
                dgDistricts.ItemsSource = results;
                if (results == null || results.Count == 0)
                    ShowMessage("Rezultati", "Nema kvartova koji zadovoljavaju kriterijume.", MessageBoxImage.Information);
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtName.Clear();
            txtStreet.Clear();
            txtStreetNumber.Clear();
            cmbCity.SelectedIndex = -1;
            dgDistricts.ItemsSource = null;
            pnlDetails.Visibility = Visibility.Collapsed;
            _selectedDistrict = null;
        }

        private void dgDistricts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDistricts.SelectedItem is not RegisterDistrictDto selected) return;
            try
            {
                _selectedDistrict = _districtService.GetByIdWithStreets(selected.Id);
                if (_selectedDistrict != null) ShowDistrictDetails(_selectedDistrict);
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void ShowDistrictDetails(RegisterDistrictDto district)
        {
            txtDistrictName.Text = district.Name;
            txtDistrictDescription.Text = district.Description;
            txtLocation.Text = $"{district.CityName}, {district.CountryName}";
            lvStreets.ItemsSource = district.Streets;
            icImages.ItemsSource = district.ImagePaths?.Count > 0 ? district.ImagePaths : null;
            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
        }

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDistrict == null) { ShowMessage("Upozorenje", "Molimo izaberite kvart.", MessageBoxImage.Warning); return; }
            try
            {
                btnJoinDistrict.IsEnabled = false;
                SetStatus("Obrada zahteva...", Colors.Gray);
                var result = _requestService.SubmitJoinRequest(_currentCitizenId, _selectedDistrict.Id);
                HandleJoinResult(result);
            }
            catch (Exception ex) { SetStatus("Greška", Colors.Red); ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
            finally { btnJoinDistrict.IsEnabled = true; }
        }

        private void HandleJoinResult(DistrictJoinResultDto result)
        {
            if (!result.Success) { SetStatus(result.Message, Colors.Red); ShowMessage("Informacija", result.Message, MessageBoxImage.Information); return; }
            if (result.IsAutoJoined)
            {
                SetStatus("✓ " + result.Message, Colors.Green);
                ShowMessage("Uspešno", $"Uspešno ste učlanjeni u kvart '{_selectedDistrict!.Name}'!", MessageBoxImage.Information);
            }
            else
            {
                SetStatus(result.Message, Colors.Orange);
                var ans = MessageBox.Show(result.Message + "\n\nŽelite li da pogledate svoje zahteve?",
                    "Zahtev kreiran", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (ans == MessageBoxResult.Yes) NavigateToMyRequests();
            }
        }

        private bool TryParseStreetNumber(out int? streetNumber)
        {
            streetNumber = null;
            if (string.IsNullOrWhiteSpace(txtStreetNumber.Text)) return true;
            if (int.TryParse(txtStreetNumber.Text, out int n)) { streetNumber = n; return true; }
            ShowMessage("Validacija", "Broj ulice mora biti ceo broj!", MessageBoxImage.Warning);
            return false;
        }

        private void SetStatus(string msg, Color color)
        {
            txtMembershipStatus.Text = msg;
            txtMembershipStatus.Foreground = new SolidColorBrush(color);
        }

        private void ShowMessage(string title, string msg, MessageBoxImage icon) =>
            MessageBox.Show(msg, title, MessageBoxButton.OK, icon);

        private void NavigateToMyRequests()
        {
            var sp = App.ServiceProvider;
            NavigationService?.Navigate(new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _currentUserId));
        }
    }
}