using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.Views.Manager.Windows;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class ManageAccessRequestsViewModel : ViewModelBase
    {
        private readonly IBuildingAccessRequestService _buildingAccessRequestService;
        private readonly long _managerId;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

        public ObservableCollection<BuildingAccessRequestItemViewModel> AccessRequests { get; } = new ObservableCollection<BuildingAccessRequestItemViewModel>();

        private string _selectedFilter = "All";
        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                if (SetProperty(ref _selectedFilter, value))
                {
                    LoadData();
                }
            }
        }

        private string _selectedSort = "Newest First";
        public string SelectedSort
        {
            get => _selectedSort;
            set
            {
                if (SetProperty(ref _selectedSort, value))
                {
                    LoadData();
                }
            }
        }

        private int _allCount;
        public int AllCount
        {
            get => _allCount;
            set => SetProperty(ref _allCount, value);
        }

        private int _pendingCount;
        public int PendingCount
        {
            get => _pendingCount;
            set => SetProperty(ref _pendingCount, value);
        }

        private int _approvedCount;
        public int ApprovedCount
        {
            get => _approvedCount;
            set => SetProperty(ref _approvedCount, value);
        }

        private int _rejectedCount;
        public int RejectedCount
        {
            get => _rejectedCount;
            set => SetProperty(ref _rejectedCount, value);
        }

        public ManageAccessRequestsViewModel(
            IBuildingAccessRequestService buildingAccessRequestService,
            ICurrentUserSession userSession,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _buildingAccessRequestService = buildingAccessRequestService;
            _managerId = userSession.UserId;
            _popupService = popupService;
            _translationService = translationService;

            SetFilterCommand = new RelayCommand(ExecuteSetFilter);

            LoadData();
        }

        public ICommand SetFilterCommand { get; }

        private void ExecuteSetFilter(object? parameter)
        {
            if (parameter is string filter)
            {
                SelectedFilter = filter;
            }
        }

        private void LoadData()
        {
            bool sortAscending = SelectedSort != "Newest First";
            BuildingAccessRequestQuery query = new BuildingAccessRequestQuery
            {
                StatusFilter = SelectedFilter,
                SortAscending = sortAscending
            };

            List<BuildingAccessRequestDto> dtos = _buildingAccessRequestService.GetRequestsForManager(_managerId, query);

            AccessRequests.Clear();
            foreach (var dto in dtos)
            {
                AccessRequests.Add(new BuildingAccessRequestItemViewModel(dto, this));
            }

            UpdateCounts();
        }

        private void UpdateCounts()
        {
            BuildingAccessRequestQuery query = new BuildingAccessRequestQuery
            {
                StatusFilter = "All"
            };

            List<BuildingAccessRequestDto> allDtos = _buildingAccessRequestService.GetRequestsForManager(_managerId, query);

            AllCount = allDtos.Count;
            PendingCount = allDtos.Count(d => d.Status == "Pending");
            ApprovedCount = allDtos.Count(d => d.Status == "Approved");
            RejectedCount = allDtos.Count(d => d.Status == "Rejected");
        }

        public void ApproveRequest(BuildingAccessRequestItemViewModel request)
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmApproveAccessRequestMessage"],
                _translationService["ConfirmApproveAccessRequestTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["ApproveAccessRequestCancelledMessage"], kind:ToastKind.Info);
                return;
            }

            _buildingAccessRequestService.ApproveRequest(request.Id);
            request.Status = "Approved";
            _popupService.ShowToast(_translationService["ApproveAccessRequestSuccessMessage"], kind: ToastKind.Success);
            LoadData();
        }

        public void RejectRequest(BuildingAccessRequestItemViewModel request)
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmRejectAccessRequestMessage"],
                _translationService["ConfirmRejectAccessRequestTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["RejectAccessRequestCancelledMessage"], kind:ToastKind.Info);
                return;
            }

            var dialog = new RejectionReasonWindow($"{request.ResidentName} {request.ResidentSurname}");
            
            if (System.Windows.Application.Current.MainWindow != null)
            {
                dialog.Owner = Window.GetWindow(System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? System.Windows.Application.Current.MainWindow);
            }

            if (dialog.ShowDialog() == true)
            {
                string rejectionReason = dialog.RejectionReason;
                _buildingAccessRequestService.RejectRequest(request.Id, rejectionReason);
                request.Status = "Rejected";
                request.RejectionReason = rejectionReason;
                _popupService.ShowToast(_translationService["RejectAccessRequestSuccessMessage"], kind: ToastKind.Success);
                LoadData();
            } else 
            {
                _popupService.ShowToast(_translationService["RejectAccessRequestCancelledMessage"], kind: ToastKind.Info);
            }
        }
    }

    public class BuildingAccessRequestItemViewModel : ViewModelBase
    {
        private readonly BuildingAccessRequestDto _dto;
        private readonly ManageAccessRequestsViewModel _parent;

        public BuildingAccessRequestItemViewModel(BuildingAccessRequestDto dto, ManageAccessRequestsViewModel parent)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));
            
            ApproveCommand = new RelayCommand(_ => _parent.ApproveRequest(this));
            RejectCommand = new RelayCommand(_ => _parent.RejectRequest(this));
        }

        public long Id => _dto.Id;
        public string ResidentName => _dto.ResidentName;
        public string ResidentSurname => _dto.ResidentSurname;
        public string Street => _dto.Street;
        public int StreetNumber => _dto.StreetNumber;
        public string NeighborhoodName => _dto.NeighborhoodName;
        public string CityName => _dto.CityName;
        public string CountryName => _dto.CountryName;
        public int ApartmentNumber => _dto.ApartmentNumber;
        public DateOnly CreatedAt => _dto.CreatedAt;

        public string Status
        {
            get => _dto.Status;
            set
            {
                if (_dto.Status != value)
                {
                    _dto.Status = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? RejectionReason
        {
            get => _dto.RejectionReason;
            set
            {
                if (_dto.RejectionReason != value)
                {
                    _dto.RejectionReason = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ApproveCommand { get; }
        public ICommand RejectCommand { get; }
    }
}
