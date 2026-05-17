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

        private List<DistrictAccessRequestDto> _allRequests = new();
        private string _currentStatusFilter = "Svi statusi";
        private bool _sortDescending = true;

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
                var citizen = _citizenService.GetByUserId(_currentUserId);
                if (citizen == null) { ShowMessage("Greška", "Podaci o građaninu nisu pronađeni.", MessageBoxImage.Error); return; }
                _currentCitizenId = citizen.Id;
                LoadRequests();
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void LoadRequests()
        {
            try
            {
                _allRequests = _requestService.GetByCitizenId(_currentCitizenId) ?? new List<DistrictAccessRequestDto>();
                ApplyFiltersAndSorting();
                if (_allRequests.Count == 0)
                    ShowMessage("Informacija", "Nemate nijedan zahtev za pristup kvartu.", MessageBoxImage.Information);
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void ApplyFiltersAndSorting()
        {
            if (dgRequests == null) return;

            var filtered = FilterByStatus(_allRequests);
            dgRequests.ItemsSource = SortByDate(filtered);
        }

        private List<DistrictAccessRequestDto> FilterByStatus(List<DistrictAccessRequestDto> list)
        {
            if (_currentStatusFilter == "Svi statusi") return list;
            return list.Where(r => r.Status == _currentStatusFilter).ToList();
        }

        private List<DistrictAccessRequestDto> SortByDate(List<DistrictAccessRequestDto> list)
        {
            return _sortDescending
                ? list.OrderByDescending(r => r.CreatedAt).ToList()
                : list.OrderBy(r => r.CreatedAt).ToList();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStatusFilter.SelectedItem is ComboBoxItem item)
            {
                _currentStatusFilter = item.Content?.ToString() ?? "Svi statusi";
                ApplyFiltersAndSorting();
            }
        }

        private void cmbDateSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbDateSort.SelectedItem is ComboBoxItem item)
            {
                _sortDescending = item.Content?.ToString() == "Najnoviji prvi";
                ApplyFiltersAndSorting();
            }
        }

        private void dgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDelete.IsEnabled = dgRequests.SelectedItem is DistrictAccessRequestDto r && r.Status == "Pending";
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadRequests();

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem is not DistrictAccessRequestDto request) return;
            if (!ConfirmDeletion(request)) return;
            ExecuteDelete(request);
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
                ShowMessage("Uspeh", "Zahtev je uspešno obrisan.", MessageBoxImage.Information);
                LoadRequests();
            }
            catch (Exception ex) { ShowMessage("Greška", ex.Message, MessageBoxImage.Error); }
        }

        private void ShowMessage(string title, string msg, MessageBoxImage icon) =>
            MessageBox.Show(msg, title, MessageBoxButton.OK, icon);
    }
}