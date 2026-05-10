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
                    ShowMessage("Greška", "Podaci o građaninu nisu pronađeni", MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Greška", $"Greška prilikom učitavanja podataka: {ex.Message}", MessageBoxImage.Error);
            }
        }

        private void LoadRequests()
        {
            try
            {
                _allRequests = _requestService.GetByCitizenId(_currentCitizenId) ?? new List<DistrictAccessRequestDto>();
                ApplyFiltersAndSorting();

                if (_allRequests.Count == 0)
                    ShowMessage("Informacija", "Nemate nijedan zahtev za pristup kvartu", MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowMessage("Greška", $"Greška prilikom učitavanja zahteva: {ex.Message}", MessageBoxImage.Error);
            }
        }

        private void ApplyFiltersAndSorting()
        {
            if (_allRequests == null || dgRequests == null)
            {
                if (dgRequests != null) dgRequests.ItemsSource = null;
                return;
            }

            var filtered = FilterByStatus(_allRequests);
            dgRequests.ItemsSource = SortByDate(filtered);
        }

        private List<DistrictAccessRequestDto> FilterByStatus(List<DistrictAccessRequestDto> requests)
        {
            if (requests == null) return new List<DistrictAccessRequestDto>();
            if (_currentStatusFilter == "Svi statusi") return requests;
            return requests.Where(r => r.Status == _currentStatusFilter).ToList();
        }

        private List<DistrictAccessRequestDto> SortByDate(List<DistrictAccessRequestDto> requests)
        {
            if (requests == null || requests.Count == 0) return new List<DistrictAccessRequestDto>();
            return _sortDescending
                ? requests.OrderByDescending(r => r.CreatedAt).ToList()
                : requests.OrderBy(r => r.CreatedAt).ToList();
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
            btnDelete.IsEnabled = dgRequests.SelectedItem is DistrictAccessRequestDto request
                && request.Status == "Pending";
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var request = dgRequests.SelectedItem as DistrictAccessRequestDto;
            if (!ValidateDeleteRequest(request)) return;
            if (!ConfirmDeletion(request!)) return;
            ExecuteDelete(request!);
        }

        // ============================================================================
        // HELPER METODI
        // ============================================================================

        private bool ValidateDeleteRequest(DistrictAccessRequestDto? request)
        {
            if (request == null)
            {
                ShowMessage("Upozorenje", "Molimo izaberite zahtev koji želite da obrišete", MessageBoxImage.Warning);
                return false;
            }
            if (request.Status != "Pending")
            {
                ShowMessage("Upozorenje", "Možete obrisati samo zahteve koji su na čekanju!", MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private bool ConfirmDeletion(DistrictAccessRequestDto request)
        {
            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete zahtev za kvart '{request.DistrictName}'?",
                "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        private void ExecuteDelete(DistrictAccessRequestDto request)
        {
            try
            {
                _requestService.Delete(request.Id, _currentCitizenId);
                ShowMessage("Uspeh", "Zahtev je uspešno obrisan", MessageBoxImage.Information);
                LoadRequests();
            }
            catch (Exception ex)
            {
                ShowMessage("Greška", $"Greška prilikom brisanja zahteva: {ex.Message}", MessageBoxImage.Error);
            }
        }

        private void ShowMessage(string title, string message, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }
    }
}