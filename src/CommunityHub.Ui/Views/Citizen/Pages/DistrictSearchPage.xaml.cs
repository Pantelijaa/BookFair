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

        private District? _selectedDistrict;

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
                // Učitaj GRADOVE umesto država
                var cities = _countryService.GetAllCities();
                cmbCity.ItemsSource = cities;

                // Učitaj ID građanina
                var citizen = _citizenService.GetByUserId(_currentUserId);
                if (citizen != null)
                {
                    _currentCitizenId = citizen.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom učitavanja podataka: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var name = string.IsNullOrWhiteSpace(txtName.Text) ? null : txtName.Text.Trim();
                var street = string.IsNullOrWhiteSpace(txtStreet.Text) ? null : txtStreet.Text.Trim();
                int? streetNumber = null;

                if (!string.IsNullOrWhiteSpace(txtStreetNumber.Text))
                {
                    if (int.TryParse(txtStreetNumber.Text, out int num))
                        streetNumber = num;
                    else
                    {
                        MessageBox.Show("Broj ulice mora biti ceo broj!",
                            "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                //  Uzmi cityId umesto countryId
                long? cityId = null;
                if (cmbCity.SelectedItem is City selectedCity)
                {
                    cityId = selectedCity.Id;
                }

                // Poziv servisa za pretragu
                var results = _districtService.Search(name, street, streetNumber, cityId);
                dgDistricts.ItemsSource = results;

                if (results == null || results.Count == 0)
                {
                    MessageBox.Show("Nema kvartova koji zadovoljavaju kriterijume",
                        "Rezultati pretrage", MessageBoxButton.OK, MessageBoxImage.Information);
                    pnlDetails.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom pretrage: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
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
            if (dgDistricts.SelectedItem is District district)
            {
                try
                {
                    // Učitaj kompletne podatke o kvartu sa ulicama
                    _selectedDistrict = _districtService.GetByIdWithStreets(district.Id);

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

        private void ShowDistrictDetails(District district)
        {
            txtDistrictName.Text = district.Name;
            txtDistrictDescription.Text = district.Description;
            txtLocation.Text = $"{district.City.Name}, {district.City.Country.Name}";
            lvStreets.ItemsSource = district.Streets;

            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
        }

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDistrict == null)
            {
                MessageBox.Show("Molimo izaberite kvart",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                btnJoinDistrict.IsEnabled = false;
                txtMembershipStatus.Text = "Obrada zahteva...";
                txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Gray);

                //  Poziv servisa koji koristi DOMENSKU LOGIKU
                var result = _requestService.SubmitJoinRequest(_currentCitizenId, _selectedDistrict.Id);

                if (result.Success)
                {
                    if (result.IsAutoJoined)
                    {
                        txtMembershipStatus.Text = "✓ " + result.Message;
                        txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Green);

                        MessageBox.Show(
                            $"Uspešno ste učlanjeni u kvart '{_selectedDistrict.Name}'!",
                            "Uspešno učlanjenje",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                    else
                    {
                        txtMembershipStatus.Text = result.Message;
                        txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Orange);

                        var msgResult = MessageBox.Show(
                            result.Message + "\n\nŽelite li da pogledate svoje zahteve?",
                            "Zahtev kreiran",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Information);

                        if (msgResult == MessageBoxResult.Yes)
                        {
                            // Navigiraj na My Requests stranicu
                            var sp = App.ServiceProvider;
                            var requestsPage = new MyRequestsPage(
                                sp.GetRequiredService<IDistrictAccessRequestService>(),
                                sp.GetRequiredService<ICitizenService>(),
                                _currentUserId);

                            this.NavigationService.Navigate(requestsPage);
                        }
                    }
                }
                else
                {
                    txtMembershipStatus.Text = result.Message;
                    txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Red);

                    MessageBox.Show(result.Message,
                        "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                txtMembershipStatus.Text = "Došlo je do greške prilikom obrade zahteva";
                txtMembershipStatus.Foreground = new SolidColorBrush(Colors.Red);

                MessageBox.Show($"Greška: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnJoinDistrict.IsEnabled = true;
            }
        }
    }
}