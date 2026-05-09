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

                var allCities = countries
                    .Where(c => c.Cities != null)
                    .SelectMany(c => c.Cities!)
                    .ToList();

                cmbCity.ItemsSource = allCities;

                var citizen = _citizenService.GetByUserId(_currentUserId);
                if (citizen != null) _currentCitizenId = citizen.Id;
            }
            catch (Exception ex)
            {
                ShowError("Greška", ex.Message);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchCriteria = GatherSearchCriteria();
                if (!ValidateSearchCriteria(searchCriteria))
                    return;

                var results = ExecuteSearch(searchCriteria);
                DisplaySearchResults(results);
            }
            catch (Exception ex)
            {
                ShowError("Greška prilikom pretrage", ex.Message);
            }
        }

        private void cmbCity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // When city is selected, load districts for that city only
                if (cmbCity.SelectedItem is CityDto selectedCity)
                {
                    var districts = _districtService.GetByCityId(selectedCity.Id);
                    dgDistricts.ItemsSource = districts;
                    pnlDetails.Visibility = Visibility.Collapsed;
                    _selectedDistrict = null;
                }
                else
                {
                    dgDistricts.ItemsSource = null;
                    pnlDetails.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ShowError("Greška", ex.Message);
            }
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
            if (dgDistricts.SelectedItem is RegisterDistrictDto selectedDistrict)
            {
                try
                {
                    // Učitaj kompletne podatke o kvartu sa ulicama
                    _selectedDistrict = _districtService.GetByIdWithStreets(selectedDistrict.Id);

                    if (_selectedDistrict != null)
                    {
                        ShowDistrictDetails(_selectedDistrict);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška prilikom učitavanja detalja: {ex.Message}",
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ShowDistrictDetails(RegisterDistrictDto district)
        {
            txtDistrictName.Text = district.Name;
            txtDistrictDescription.Text = district.Description;
            txtLocation.Text = $"{district.CityName}, {district.CountryName}";
            lvStreets.ItemsSource = district.Streets;

            // Prikaz slika
            if (district.ImagePaths != null && district.ImagePaths.Any())
            {
                icImages.ItemsSource = district.ImagePaths;
            }
            else
            {
                icImages.ItemsSource = null;
            }

            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
        }

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateDistrictSelection())
                return;

            try
            {
                SetProcessingState();
                var result = SubmitDistrictJoinRequest();
                HandleJoinResult(result);
            }
            catch (Exception ex)
            {
                ShowJoinError(ex);
            }
            finally
            {
                ResetButtonState();
            }
        }
        // ============================================================================
// HELPER METODI ZA btnSearch_Click
// ============================================================================
 
private SearchCriteriaDto GatherSearchCriteria()
        {
            return new SearchCriteriaDto
            {
                Name = string.IsNullOrWhiteSpace(txtName.Text) ? null : txtName.Text.Trim(),
                Street = string.IsNullOrWhiteSpace(txtStreet.Text) ? null : txtStreet.Text.Trim(),
                StreetNumber = ParseStreetNumber(),
                CityId = GetSelectedCityId()
            };
        }

        private int? ParseStreetNumber()
        {
            if (string.IsNullOrWhiteSpace(txtStreetNumber.Text))
                return null;

            return int.TryParse(txtStreetNumber.Text, out int num) ? num : null;
        }

        private long? GetSelectedCityId()
        {
            return cmbCity.SelectedItem is CityDto selectedCity ? selectedCity.Id : null;
        }

        private bool ValidateSearchCriteria(SearchCriteriaDto criteria)
        {
            if (!string.IsNullOrWhiteSpace(txtStreetNumber.Text) && !criteria.StreetNumber.HasValue)
            {
                ShowWarning("Validacija", "Broj ulice mora biti ceo broj!");
                return false;
            }
            return true;
        }

        private List<RegisterDistrictDto> ExecuteSearch(SearchCriteriaDto criteria)
        {
            return _districtService.Search(
                criteria.Name,
                criteria.Street,
                criteria.StreetNumber,
                criteria.CityId
            );
        }

        private void DisplaySearchResults(List<RegisterDistrictDto> results)
        {
            dgDistricts.ItemsSource = results;

            if (results == null || results.Count == 0)
            {
                ShowInfo("Rezultati pretrage", "Nema kvartova koji zadovoljavaju kriterijume");
                pnlDetails.Visibility = Visibility.Collapsed;
            }
        }

        // ============================================================================
        // HELPER METODI ZA btnJoinDistrict_Click
        // ============================================================================

        private bool ValidateDistrictSelection()
        {
            if (_selectedDistrict == null)
            {
                ShowWarning("Upozorenje", "Molimo izaberite kvart");
                return false;
            }
            return true;
        }

        private void SetProcessingState()
        {
            btnJoinDistrict.IsEnabled = false;
            txtMembershipStatus.Text = "Obrada zahteva...";
            txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Gray);
        }

        private void ResetButtonState()
        {
            btnJoinDistrict.IsEnabled = true;
        }

        private DistrictJoinResultDto SubmitDistrictJoinRequest()
        {
            return _requestService.SubmitJoinRequest(_currentCitizenId, _selectedDistrict!.Id);
        }

        private void HandleJoinResult(DistrictJoinResultDto result)
        {
            if (!result.Success)
            {
                ShowFailureResult(result.Message);
                return;
            }

            if (result.IsAutoJoined)
                ShowAutoJoinSuccess(result.Message);
            else
                ShowManualRequestSuccess(result.Message);
        }

        private void ShowAutoJoinSuccess(string message)
        {
            txtMembershipStatus.Text = "✓ " + message;
            txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Green);
            ShowInfo("Uspešno učlanjenje", $"Uspešno ste učlanjeni u kvart '{_selectedDistrict!.Name}'!");
        }

        private void ShowManualRequestSuccess(string message)
        {
            txtMembershipStatus.Text = message;
            txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Orange);

            var result = ShowYesNo("Zahtev kreiran",
                message + "\n\nŽelite li da pogledate svoje zahteve?");

            if (result == MessageBoxResult.Yes)
                NavigateToMyRequests();
        }

        private void ShowFailureResult(string message)
        {
            txtMembershipStatus.Text = message;
            txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Red);
            ShowInfo("Informacija", message);
        }

        private void ShowJoinError(Exception ex)
        {
            txtMembershipStatus.Text = "Došlo je do greške prilikom obrade zahteva";
            txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Red);
            ShowError("Greška", ex.Message);
        }

        // ============================================================================
        // UTILITY METODI
        // ============================================================================

        private void ShowError(string title, string message)
        {
            MessageBox.Show($"{message}", title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowWarning(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowInfo(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private MessageBoxResult ShowYesNo(string title, string message)
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Information);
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