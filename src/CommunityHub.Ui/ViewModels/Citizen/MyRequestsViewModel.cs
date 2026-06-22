using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class MyRequestsViewModel : ViewModelBase
    {
        private readonly IDistrictAccessRequestService _requestService;
        private readonly ICitizenService _citizenService;
        private readonly long _userId;
        private long _citizenId;
        private List<DistrictAccessRequestDto> _allRequests = new();

        // --- Filter / sort state ---
        private string _statusFilter = "Svi statusi";
        public string StatusFilter
        {
            get => _statusFilter;
            set { if (SetProperty(ref _statusFilter, value)) Refresh(); }
        }

        private bool _sortDescending = true;
        public bool SortDescending
        {
            get => _sortDescending;
            set { if (SetProperty(ref _sortDescending, value)) Refresh(); }
        }

        // --- Displayed list ---
        private ObservableCollection<DistrictAccessRequestDto> _requests = new();
        public ObservableCollection<DistrictAccessRequestDto> Requests
        {
            get => _requests;
            set => SetProperty(ref _requests, value);
        }

        // --- Selected ---
        private DistrictAccessRequestDto? _selectedRequest;
        public DistrictAccessRequestDto? SelectedRequest
        {
            get => _selectedRequest;
            set { if (SetProperty(ref _selectedRequest, value)) OnPropertyChanged(nameof(CanDelete)); }
        }

        public bool CanDelete => string.Equals(_selectedRequest?.Status, "pending", StringComparison.OrdinalIgnoreCase);

        // --- Messages ---
        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

        private string _infoMessage = string.Empty;
        public string InfoMessage { get => _infoMessage; set => SetProperty(ref _infoMessage, value); }

        // --- Commands ---
        public ICommand RefreshCommand { get; }
        public ICommand DeleteCommand { get; }

        public MyRequestsViewModel(
            IDistrictAccessRequestService requestService,
            ICitizenService citizenService,
            long userId)
        {
            _requestService = requestService;
            _citizenService = citizenService;
            _userId = userId;

            RefreshCommand = new RelayCommand(_ => LoadRequests());
            DeleteCommand = new RelayCommand(_ => DeleteSelected(), _ => CanDelete);

            LoadCitizenThenRequests();
        }

        private void LoadCitizenThenRequests()
        {
            try
            {
                var citizen = _citizenService.GetByUserId(_userId);
                if (citizen == null) { ErrorMessage = "Podaci o građaninu nisu pronađeni."; return; }
                _citizenId = citizen.Id;
                LoadRequests();
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        public void LoadRequests()
        {
            try
            {
                _allRequests = _requestService.GetByCitizenId(_citizenId) ?? new List<DistrictAccessRequestDto>();
                Refresh();
                InfoMessage = _allRequests.Count == 0 ? "Nemate nijedan zahtev za pristup kvartu." : string.Empty;
                ErrorMessage = string.Empty;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void Refresh()
        {
            var filtered = ApplyStatusFilter(_allRequests);
            var sorted = ApplySort(filtered);
            Requests = new ObservableCollection<DistrictAccessRequestDto>(sorted);
        }

        private List<DistrictAccessRequestDto> ApplyStatusFilter(List<DistrictAccessRequestDto> list)
        {
            if (StatusFilter == "Svi statusi") return list;
            return list.Where(r => string.Equals(r.Status, StatusFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private List<DistrictAccessRequestDto> ApplySort(List<DistrictAccessRequestDto> list)
        {
            return SortDescending
                ? list.OrderByDescending(r => r.CreatedAt).ToList()
                : list.OrderBy(r => r.CreatedAt).ToList();
        }

        private void DeleteSelected()
        {
            if (_selectedRequest == null || !CanDelete) return;

            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete zahtev za kvart '{_selectedRequest.DistrictName}'?",
                "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _requestService.Delete(_selectedRequest.Id, _citizenId);
                InfoMessage = "Zahtev je uspešno obrisan.";
                ErrorMessage = string.Empty;
                LoadRequests();
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }
    }
}