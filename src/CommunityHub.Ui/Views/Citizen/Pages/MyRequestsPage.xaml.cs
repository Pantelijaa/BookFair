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
                MessageBox.Show($"Trenutni korisnik ID: {_currentUserId}\nPronađeni građanin ID: {citizen?.Id}",
                    "Debug Info", MessageBoxButton.OK, MessageBoxImage.Information);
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
            var request = GetSelectedRequest();
            if (!ValidateDeleteRequest(request))
                return;

            if (!ConfirmDeletion(request!))
                return;

            ExecuteDelete(request!);
        }

        // ============================================================================
        // HELPER METODI
        // ============================================================================

        private DistrictAccessRequestDto? GetSelectedRequest()
        {
            return dgRequests.SelectedItem as DistrictAccessRequestDto;
        }

        private bool ValidateDeleteRequest(DistrictAccessRequestDto? request)
        {
            if (request == null)
            {
                ShowWarning("Upozorenje", "Molimo izaberite zahtev koji želite da obrišete");
                return false;
            }

            if (request.Status != "Pending")
            {
                ShowWarning("Upozorenje", "Možete obrisati samo zahteve koji su na čekanju!");
                return false;
            }

            return true;
        }

        private bool ConfirmDeletion(DistrictAccessRequestDto request)
        {
            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete zahtev za kvart '{request.DistrictName}'?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }

        private void ExecuteDelete(DistrictAccessRequestDto request)
        {
            try
            {
                _requestService.Delete(request.Id, _currentCitizenId);
                ShowSuccess("Uspeh", "Zahtev je uspešno obrisan");
                LoadRequests();
            }
            catch (Exception ex)
            {
                ShowError("Greška", $"Greška prilikom brisanja zahteva: {ex.Message}");
            }
        }

        private void ShowWarning(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowSuccess(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowError(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}