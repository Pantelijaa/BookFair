using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MyRequestsPage : Page
    {
        private readonly IDistrictAccessRequestService _requestService;
        private readonly ICitizenService _citizenService;
        private readonly long _currentUserId;
        private long _currentCitizenId;

        public MyRequestsPage(
            IDistrictAccessRequestService requestService,
            ICitizenService citizenService,
            long userId)
        {
            InitializeComponent();

            _requestService = requestService;
            _citizenService = citizenService;
            _currentUserId = userId;

            LoadCitizenAndRequests();
        }

        private void LoadCitizenAndRequests()
        {
            try
            {
                // Pronađi ID građanina
                var citizen = _citizenService.GetByUserId(_currentUserId);
                if (citizen != null)
                {
                    _currentCitizenId = citizen.Id;
                    LoadRequests();
                }
                else
                {
                    MessageBox.Show("Podaci o građaninu nisu pronađeni",
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom učitavanja podataka: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRequests()
        {
            try
            {
                var requests = _requestService.GetByCitizenId(_currentCitizenId);
                dgRequests.ItemsSource = requests;

                if (requests == null || requests.Count == 0)
                {
                    MessageBox.Show("Nemate nijedan zahtev za pristup kvartu",
                        "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom učitavanja zahteva: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgRequests.SelectedItem is DistrictAccessRequestDto request)
            {
                // Omogući brisanje samo za Pending zahteve
                btnDelete.IsEnabled = request.Status == "Pending";
            }
            else
            {
                btnDelete.IsEnabled = false;
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem is DistrictAccessRequestDto request)
            {
                if (request.Status != "Pending")
                {
                    MessageBox.Show("Možete obrisati samo zahteve koji su na čekanju!",
                        "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete zahtev za kvart '{request.DistrictName}'?",
                    "Potvrda brisanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _requestService.Delete(request.Id, _currentCitizenId);

                        MessageBox.Show("Zahtev je uspešno obrisan",
                            "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);

                        LoadRequests();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška prilikom brisanja zahteva: {ex.Message}",
                            "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite zahtev koji želite da obrišete",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}