using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class SharedRoomRequestsViewModel : ViewModelBase
    {
        private ObservableCollection<SharedRoomBookingRequestDTO> _allRequests;
        private ObservableCollection<SharedRoomBookingRequestDTO> _filteredRequests;

        public ObservableCollection<SharedRoomBookingRequestDTO> FilteredRequests
        {
            get => _filteredRequests;
            set { SetProperty(ref _filteredRequests, value); }
        }

        private int _totalCount;
        public int TotalCount
        {
            get => _totalCount;
            set { SetProperty(ref _totalCount, value); }
        }

        private int _pendingCount;
        public int PendingCount
        {
            get => _pendingCount;
            set { SetProperty(ref _pendingCount, value); }
        }

        private int _resolvedCount;
        public int ResolvedCount
        {
            get => _resolvedCount;
            set { SetProperty(ref _resolvedCount, value); }
        }

        public ICommand FilterAllCommand { get; }
        public ICommand FilterPendingCommand { get; }
        public ICommand FilterResolvedCommand { get; }
        public ICommand RejectCommand { get; }
        public ICommand AssignSlotCommand { get; }

        public SharedRoomRequestsViewModel()
        {
            FilterAllCommand = new RelayCommand(_ => ApplyFilter("All"));
            FilterPendingCommand = new RelayCommand(_ => ApplyFilter("Pending"));
            FilterResolvedCommand = new RelayCommand(_ => ApplyFilter("Resolved"));
            RejectCommand = new RelayCommand(RejectRequest);
            AssignSlotCommand = new RelayCommand(AssignSlot);
        }

        public void SetRequests(ObservableCollection<SharedRoomBookingRequestDTO> requests)
        {
            _allRequests = requests ?? new ObservableCollection<SharedRoomBookingRequestDTO>();
            TotalCount = _allRequests.Count;
            PendingCount = _allRequests.Count(r => r.Status == "Pending" || r.Status == "DateChanged");
            ResolvedCount = _allRequests.Count(r => r.Status == "Approved" || r.Status == "Rejected");

            ApplyFilter("All");
        }

        private void ApplyFilter(string filter)
        {
            if (_allRequests == null) return;

            if (filter == "All")
            {
                FilteredRequests = new ObservableCollection<SharedRoomBookingRequestDTO>(_allRequests);
            }
            else if (filter == "Pending")
            {
                FilteredRequests = new ObservableCollection<SharedRoomBookingRequestDTO>(_allRequests.Where(r => r.Status == "Pending" || r.Status == "DateChanged"));
            }
            else if (filter == "Resolved")
            {
                FilteredRequests = new ObservableCollection<SharedRoomBookingRequestDTO>(_allRequests.Where(r => r.Status == "Approved" || r.Status == "Rejected"));
            }
        }

        private void RejectRequest(object parameter)
        {
            
        }

        private void AssignSlot(object parameter)
        {
            
        }
    }
}
