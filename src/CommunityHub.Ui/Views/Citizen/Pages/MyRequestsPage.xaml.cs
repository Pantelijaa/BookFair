using System;
using System.Collections.Generic;
using System.Linq;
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

        private List<DistrictAccessRequestDto> _allRequests;
        private string _currentStatusFilter = "Svi statusi";
        private bool _sortDescending = true; // Najnoviji prvi

        public MyRequestsPage(
            IDistrictAccessRequestService requestService,
            ICitizenService citizenService,
            long userId)
        {
            InitializeComponent();

            _requestService = requestService;
            _citizenService = citizenService;
            _currentUserId = userId;
            _allRequests = new List<DistrictAccessRequestDto>();

            LoadCitizenAndRequests();
        }

        private void LoadCitizenAndRequests()
        {
            try
            {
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
                _allRequests = _requestService.GetByCitizenId(_currentCitizenId);

                if (_allRequests == null)
                    _allRequests = new List<DistrictAccessRequestDto>();

                ApplyFiltersAndSorting();

                if (_allRequests.Count == 0)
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

        private void ApplyFiltersAndSorting()
        {
            if (_allRequests == null || dgRequests == null)
            {
                if (dgRequests != null)
                    dgRequests.ItemsSource = null;
                return;
            }

            var filtered = FilterByStatus(_allRequests);
            var sorted = SortByDate(filtered);
            dgRequests.ItemsSource = sorted;
        }

        private List<DistrictAccessRequestDto> FilterByStatus(List<DistrictAccessRequestDto> requests)
        {
            if (requests == null)
                return new List<DistrictAccessRequestDto>();

            if (_currentStatusFilter == "Svi statusi")
                return requests;

            return requests.Where(r => r.Status == _currentStatusFilter).ToList();
        }

        private List<DistrictAccessRequestDto> SortByDate(List<DistrictAccessRequestDto> requests)
        {
            if (requests == null || requests.Count == 0)
                return new List<DistrictAccessRequestDto>();

            if (_sortDescending)
                return requests.OrderByDescending(r => r.CreatedAt).ToList();
            else
                return requests.OrderBy(r => r.CreatedAt).ToList();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStatusFilter.SelectedItem is ComboBoxItem selected)
            {
                _currentStatusFilter = selected.Content.ToString();
                ApplyFiltersAndSorting();
            }
        }

        private void cmbDateSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbDateSort.SelectedItem is ComboBoxItem selected)
            {
                _sortDescending = selected.Content.ToString() == "Najnoviji prvi";
                ApplyFiltersAndSorting();
            }
        }

        private void dgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgRequests.SelectedItem is DistrictAccessRequestDto request)
            {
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