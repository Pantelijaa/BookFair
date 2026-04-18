using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Views.Manager;
using System.Collections;
using CommunityHub.Ui.Views.Manager.Pages;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class ManageAccessRequestsViewModel : ViewModelBase
    {
        private readonly IBuildingAccessRequestService _buildingAccessRequestService;
        private readonly long _managerId;

        public ObservableCollection<BuildingAccessRequestItemViewModel> AccessRequests { get; }
        public CollectionViewSource RequestsViewSource { get; }

        private string _selectedFilter = "All";
        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                if (SetProperty(ref _selectedFilter, value))
                {
                    RequestsViewSource.View?.Refresh();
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
                    ApplySorting();
                }
            }
        }

        public ManageAccessRequestsViewModel(IBuildingAccessRequestService buildingAccessRequestService)
        {
            if (DesignerProperties.GetIsInDesignMode(new DependencyObject())) return;

            _buildingAccessRequestService = buildingAccessRequestService;

            HomeWindow parentWindow = System.Windows.Application.Current.Windows.OfType<HomeWindow>().FirstOrDefault() 
                                      ?? throw new InvalidOperationException("HomeWindow is not currently open.");
            _managerId = parentWindow._userId;
            List<BuildingAccessRequestDto> dtos = _buildingAccessRequestService.GetRequestsForManager(_managerId);
            IEnumerable<BuildingAccessRequestItemViewModel> viewModels = dtos.Select(dto => new BuildingAccessRequestItemViewModel(dto, this));
            
            AccessRequests = new ObservableCollection<BuildingAccessRequestItemViewModel>(viewModels);

            RequestsViewSource = new CollectionViewSource { Source = AccessRequests };
            RequestsViewSource.Filter += FilterRequests;
            ApplySorting();
        }

        private void FilterRequests(object sender, FilterEventArgs e)
        {
            if (e.Item is BuildingAccessRequestItemViewModel request)
            {
                if (string.IsNullOrEmpty(SelectedFilter) || SelectedFilter == "All")
                {
                    e.Accepted = true;
                }
                else
                {
                    e.Accepted = request.Status.Equals(SelectedFilter, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private void ApplySorting()
        {
            if (RequestsViewSource.View == null) return;
            
            RequestsViewSource.View.SortDescriptions.Clear();
            if (SelectedSort == "Newest First")
            {
                RequestsViewSource.View.SortDescriptions.Add(new SortDescription(nameof(BuildingAccessRequestItemViewModel.CreatedAt), ListSortDirection.Descending));
            }
            else
            {
                RequestsViewSource.View.SortDescriptions.Add(new SortDescription(nameof(BuildingAccessRequestItemViewModel.CreatedAt), ListSortDirection.Ascending));
            }
        }

        public void ApproveRequest(BuildingAccessRequestItemViewModel request)
        {
            MessageBoxResult dialog = MessageBox.Show($"Are you sure you want to approve the access request from {request.ResidentName} {request.ResidentSurname}?", 
                "Confirm Approval", MessageBoxButton.YesNo);
            if (dialog == MessageBoxResult.Yes)
            {
                _buildingAccessRequestService.ApproveRequest(request.Id);
                request.Status = "Approved";
                RequestsViewSource.View?.Refresh();
            }
        }

        public void RejectRequest(BuildingAccessRequestItemViewModel request)
        {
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
                RequestsViewSource.View?.Refresh();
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
