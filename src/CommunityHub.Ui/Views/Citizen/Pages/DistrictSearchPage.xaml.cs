using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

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

        // Image navigation
        private List<string> _imagePaths = new();
        private int _currentImageIndex = 0;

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
                // Extract street name without the trailing number (kept in txtStreet so the user sees it).
                string? street = null;
                if (!string.IsNullOrWhiteSpace(txtStreet.Text))
                {
                    var rawParts = txtStreet.Text.Trim().Split(' ');
                    if (rawParts.Length > 1 && int.TryParse(rawParts[^1], out _))
                        street = string.Join(" ", rawParts[..^1]);
                    else
                        street = txtStreet.Text.Trim();
                }
                long? cityId = cmbCity.SelectedItem is CityDto city ? city.Id : null;
                var results = _districtService.Search(name, street, streetNumber, cityId);
                dgDistricts.ItemsSource = results;
                pnlDetails.Visibility = Visibility.Collapsed;
                pnlPlaceholder.Visibility = Visibility.Visible;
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
            pnlPlaceholder.Visibility = Visibility.Visible;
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

            // Image navigation setup
            _imagePaths = district.ImagePaths ?? new List<string>();
            _currentImageIndex = 0;
            icImages.ItemsSource = _imagePaths; // compatibility
            ShowCurrentImage();

            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
            pnlPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void ShowCurrentImage()
        {
            if (_imagePaths.Count == 0)
            {
                imgCurrent.Source = null;
                txtImageCounter.Text = "Nema slika";
                btnPrevImage.IsEnabled = false;
                btnNextImage.IsEnabled = false;
                return;
            }

            try
            {
                var uri = new Uri(_imagePaths[_currentImageIndex], UriKind.RelativeOrAbsolute);
                imgCurrent.Source = new BitmapImage(uri);
            }
            catch { imgCurrent.Source = null; }

            txtImageCounter.Text = $"{_currentImageIndex + 1} / {_imagePaths.Count}";
            btnPrevImage.IsEnabled = _imagePaths.Count > 1;
            btnNextImage.IsEnabled = _imagePaths.Count > 1;
        }

        private void btnPrevImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            _currentImageIndex = (_currentImageIndex - 1 + _imagePaths.Count) % _imagePaths.Count;
            ShowCurrentImage();
        }

        private void btnNextImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            _currentImageIndex = (_currentImageIndex + 1) % _imagePaths.Count;
            ShowCurrentImage();
        }

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDistrict == null)
            {
                ShowMessage("Upozorenje", "Molimo izaberite kvart.", MessageBoxImage.Warning);
                return;
            }
            try
            {
                btnJoinDistrict.IsEnabled = false;
                SetStatus("Obrada zahteva...", Colors.Gray);
                var result = _requestService.SubmitJoinRequest(_currentCitizenId, _selectedDistrict.Id);
                HandleJoinResult(result);
            }
            catch (Exception ex)
            {
                SetStatus("Greška", Colors.Red);
                ShowMessage("Greška", ex.Message, MessageBoxImage.Error);
            }
            finally { btnJoinDistrict.IsEnabled = true; }
        }

        private void HandleJoinResult(DistrictJoinResultDto result)
        {
            if (!result.Success)
            {
                SetStatus(result.Message, Colors.Red);
                ShowMessage("Informacija", result.Message, MessageBoxImage.Information);
                return;
            }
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
            // Parse street number from the combined txtStreet field WITHOUT modifying the TextBox.
            // If the last token is a number it becomes the street-number filter;
            // the street name passed to Search() is everything before it.
            if (string.IsNullOrWhiteSpace(txtStreet.Text)) return true;
            var parts = txtStreet.Text.Trim().Split(' ');
            if (parts.Length > 1 && int.TryParse(parts[^1], out int n))
                streetNumber = n;
            return true;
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
