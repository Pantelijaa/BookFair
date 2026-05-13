using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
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
            catch (Exception ex)
            {
                ShowMessage("Greška", ex.Message, MessageBoxImage.Error);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var criteria = GatherSearchCriteria();
                if (!ValidateSearchCriteria(criteria)) return;
                DisplaySearchResults(_districtService.Search(criteria.Name, criteria.Street, criteria.StreetNumber, criteria.CityId));
            }
            catch (Exception ex)
            {
                ShowMessage("Greška prilikom pretrage", ex.Message, MessageBoxImage.Error);
            }
        }

     /*   private void cmbCity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cmbCity.SelectedItem is CityDto selectedCity)
                {
                    dgDistricts.ItemsSource = _districtService.GetByCityId(selectedCity.Id);
                  //  pnlDetails.Visibility = Visibility.Collapsed;
                    _selectedDistrict = null;
                }
                else
                {
                    dgDistricts.ItemsSource = null;
                   // pnlDetails.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Greška", ex.Message, MessageBoxImage.Error);
            }
        }
     */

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
            if (dgDistricts.SelectedItem is not RegisterDistrictDto selectedDistrict) return;
            try
            {
                _selectedDistrict = _districtService.GetByIdWithStreets(selectedDistrict.Id);
                if (_selectedDistrict != null) ShowDistrictDetails(_selectedDistrict);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom učitavanja detalja: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowDistrictDetails(RegisterDistrictDto district)
        {
            txtDistrictName.Text = district.Name;
            txtDistrictDescription.Text = district.Description;
            txtLocation.Text = $"{district.CityName}, {district.CountryName}";
            lvStreets.ItemsSource = district.Streets;
            icImages.ItemsSource = (district.ImagePaths != null && district.ImagePaths.Any()) ? district.ImagePaths : null;
            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
        }

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDistrict == null)
            {
                ShowMessage("Upozorenje", "Molimo izaberite kvart", MessageBoxImage.Warning);
                return;
            }
            try
            {
                btnJoinDistrict.IsEnabled = false;
                SetStatusText("Obrada zahteva...", Colors.Gray);
                HandleJoinResult(_requestService.SubmitJoinRequest(_currentCitizenId, _selectedDistrict.Id));
            }
            catch (Exception ex)
            {
                SetStatusText("Došlo je do greške prilikom obrade zahteva", Colors.Red);
                ShowMessage("Greška", ex.Message, MessageBoxImage.Error);
            }
            finally
            {
                btnJoinDistrict.IsEnabled = true;
            }
        }

        // ============================================================================
        // HELPER METODI
        // ============================================================================

        private SearchCriteriaDto GatherSearchCriteria()
        {
            int? streetNumber = null;
            if (!string.IsNullOrWhiteSpace(txtStreetNumber.Text) && int.TryParse(txtStreetNumber.Text, out int num))
                streetNumber = num;

            return new SearchCriteriaDto
            {
                Name = string.IsNullOrWhiteSpace(txtName.Text) ? null : txtName.Text.Trim(),
                Street = string.IsNullOrWhiteSpace(txtStreet.Text) ? null : txtStreet.Text.Trim(),
                StreetNumber = streetNumber,
                CityId = cmbCity.SelectedItem is CityDto city ? city.Id : null
            };
        }

        private bool ValidateSearchCriteria(SearchCriteriaDto criteria)
        {
            if (!string.IsNullOrWhiteSpace(txtStreetNumber.Text) && !criteria.StreetNumber.HasValue)
            {
                ShowMessage("Validacija", "Broj ulice mora biti ceo broj!", MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void DisplaySearchResults(List<RegisterDistrictDto> results)
        {
            dgDistricts.ItemsSource = results;
            if (results == null || results.Count == 0)
            {
                ShowMessage("Rezultati pretrage", "Nema kvartova koji zadovoljavaju kriterijume", MessageBoxImage.Information);
                pnlDetails.Visibility = Visibility.Collapsed;
            }
        }

        private void HandleJoinResult(DistrictJoinResultDto result)
        {
            if (!result.Success)
            {
                SetStatusText(result.Message, Colors.Red);
                ShowMessage("Informacija", result.Message, MessageBoxImage.Information);
                return;
            }

            if (result.IsAutoJoined)
            {
                SetStatusText("✓ " + result.Message, Colors.Green);
                ShowMessage("Uspešno učlanjenje", $"Uspešno ste učlanjeni u kvart '{_selectedDistrict!.Name}'!", MessageBoxImage.Information);
            }
            else
            {
                SetStatusText(result.Message, Colors.Orange);
                var answer = MessageBox.Show(result.Message + "\n\nŽelite li da pogledate svoje zahteve?",
                    "Zahtev kreiran", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (answer == MessageBoxResult.Yes) NavigateToMyRequests();
            }
        }

        private void SetStatusText(string message, Color color)
        {
            txtMembershipStatus.Text = message;
            txtMembershipStatus.Foreground = new SolidColorBrush(color);
        }

        private void ShowMessage(string title, string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        private void NavigateToMyRequests()
        {
            var sp = App.ServiceProvider;
            var requestsPage = new MyRequestsPage(
                sp.GetRequiredService<IDistrictAccessRequestService>(),
                sp.GetRequiredService<ICitizenService>(),
                _currentUserId);
            this.NavigationService.Navigate(requestsPage);
        }

        // ============================================================================
        // HELPER DTO
        // ============================================================================

        private class SearchCriteriaDto
        {
            public string? Name { get; set; }
            public string? Street { get; set; }
            public int? StreetNumber { get; set; }
            public long? CityId { get; set; }
        }
    }
}