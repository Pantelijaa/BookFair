using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator.Pages;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class RequestManagmentViewModel : ViewModelBase
    {
        private readonly IDistrictAccessRequestService _requestService;
        private readonly IDistrictMembershipService _membershipService;
        private readonly long _coordinatorId;

        private ObservableCollection<DistrictAccessRequestDto> _requests;
        public ObservableCollection<DistrictAccessRequestDto> Requests
        {
            get => _requests;
            set => SetProperty(ref _requests, value);
        }

        private ObservableCollection<DistrictMembershipDto> _memberships;
        public ObservableCollection<DistrictMembershipDto> Memberships
        {
            get => _memberships;
            set => SetProperty(ref _memberships, value);
        }

        private string _selectedStatus;
        public string SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }

        private string _selectedSortOrder;
        public string SelectedSortOrder
        {
            get => _selectedSortOrder;
            set => SetProperty(ref _selectedSortOrder, value);
        }

        private string _rejectionReason;
        public string RejectionReason
        {
            get => _rejectionReason;
            set => SetProperty(ref _rejectionReason, value);
        }

        private DistrictAccessRequestDto _selectedRequest;
        public DistrictAccessRequestDto SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPendingRequestSelected));
            }
        }

        public bool IsPendingRequestSelected =>
            _selectedRequest?.Status == "Pending";

        private RelayCommand _applyFiltersCommand;
        public ICommand ApplyFiltersCommand
        {
            get => _applyFiltersCommand ??= new RelayCommand(_ => ApplyFilters());
        }

        private RelayCommand _approveCommand;
        public ICommand ApproveCommand
        {
            get => _approveCommand ??= new RelayCommand(param => 
            {
                if (SelectedRequest is DistrictAccessRequestDto request)
                {
                    Approve(request);
                }
            });
        }

        private RelayCommand _rejectCommand;
        public ICommand RejectCommand
        {
            get => _rejectCommand ??= new RelayCommand(param =>
            {
                if (SelectedRequest is DistrictAccessRequestDto request)
                {
                    Reject(request);
                }
            });
        }

        public RequestManagmentViewModel(
            IDistrictAccessRequestService requestService,
            IDistrictMembershipService membershipService,
            long coordinatorId)
        {
            _requestService = requestService;
            _membershipService = membershipService;
            _coordinatorId = coordinatorId;

            _requests = new ObservableCollection<DistrictAccessRequestDto>();
            _memberships = new ObservableCollection<DistrictMembershipDto>();
            _selectedStatus = "Sve";
            _selectedSortOrder = "Najnovije prvo";
            _rejectionReason = string.Empty;

            LoadRequests();
            LoadMemberships();
        }

        public void LoadRequests()
        {
            var status = "";
            if (_selectedStatus == "Sve")
            {
                status = null;
            }
            if(_selectedStatus == "Na čekanju")
            {
                status = "Pending";
            }
            if(_selectedStatus == "Odbijeno")
            {
                status = "Rejected";
            }
            if(_selectedStatus == "Odobreno")
            {
                status = "Approved";
            }
            var sortOrder = _selectedSortOrder == "Najnovije prvo" ? "desc" : "asc";
            var requests = _requestService.GetAll(_coordinatorId, status, sortOrder);
            Requests = new ObservableCollection<DistrictAccessRequestDto>(requests);
        }

        private void LoadMemberships()
        {
            var memberships = _membershipService.GetDistrictMembershipsByCoordinatorId(_coordinatorId);
            Memberships = new ObservableCollection<DistrictMembershipDto>(memberships);
        }

        public void ApplyFilters()
        {
            LoadRequests();
        }

        public void Approve(DistrictAccessRequestDto request)
        {
            MessageBox.Show("Test");
            if (request.Status != "Pending")
            {
                throw new InvalidOperationException("Only pending requests can be approved.");
            }

            try
            {
                _requestService.Approve(request.Id);
                LoadRequests();
                
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to approve request. Error: {ex.Message}", ex);
            }
        }

        public void Reject(DistrictAccessRequestDto request)
        {
            if (request.Status == "Approved")
            {
                throw new InvalidOperationException("Once approved a request can't be rejected.");
            }

            try
            {
                var rejectionDialog = new RejectionReasonDialog();
                rejectionDialog.ShowDialog();
                if (rejectionDialog.DialogResult == true)
                {
                    _requestService.Reject(request.Id, rejectionDialog.RejectionReason);
                    LoadRequests();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to reject request. Error: {ex.Message}", ex);
            }
        }
    }
}
