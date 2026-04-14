using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for ManageAccessRequestsPage.xaml
    /// </summary>
    public partial class ManageAccessRequestsPage : Page, INotifyPropertyChanged
    {
        private readonly IBuildingAccessRequestService _buildingAccessRequestService;
        private readonly long _managerId;

        private ObservableCollection<BuildingAccessRequestDto> _accessRequests;
        public ObservableCollection<BuildingAccessRequestDto> AccessRequests
        {
            get => _accessRequests;
            set
            {
                _accessRequests = value;
                OnPropertyChanged(nameof(AccessRequests));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ManageAccessRequestsPage()
        {
            InitializeComponent();
            HomeWindow parentWindow = System.Windows.Application.Current.Windows.OfType<HomeWindow>().FirstOrDefault() 
                                      ?? throw new InvalidOperationException("HomeWindow is not currently open.");
            _managerId = parentWindow._userId;
            _buildingAccessRequestService = App.ServiceProvider.GetRequiredService<IBuildingAccessRequestService>();
            AccessRequests = new ObservableCollection<BuildingAccessRequestDto>(_buildingAccessRequestService.GetRequestsForManager(_managerId));
            this.DataContext = this;
        }
        
        private void FilterRequests(object sender, FilterEventArgs e)
        {
            if (e.Item is BuildingAccessRequestDto request)
            {
                if (FilterComboBox == null || FilterComboBox.SelectedItem == null) return;
                
                string filterStr = (FilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All";

                if (filterStr == "All")
                {
                    e.Accepted = true;
                }
                else
                {
                    e.Accepted = request.Status.Equals(filterStr, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.Resources["RequestsViewSource"] is CollectionViewSource cvs)
            {
                cvs.View?.Refresh();
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.Resources["RequestsViewSource"] is CollectionViewSource cvs && cvs.View != null)
            {
                string sortStr = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Newest First";
                cvs.View.SortDescriptions.Clear();
                
                if (sortStr == "Newest First")
                {
                    cvs.View.SortDescriptions.Add(new SortDescription("CreatedAt", ListSortDirection.Descending));
                }
                else
                {
                    cvs.View.SortDescriptions.Add(new SortDescription("CreatedAt", ListSortDirection.Ascending));
                }
            }
        }

        private void Approve_Request_Click(object sender, RoutedEventArgs e)
        {
           if (sender is Button button && button.DataContext is BuildingAccessRequestDto request)
            {
                MessageBoxResult dialog = MessageBox.Show($"Are you sure you want to approve the access request from {request.ResidentName} {request.ResidentSurname}?", 
                    "Confirm Approval", MessageBoxButton.YesNo);
                if (dialog == MessageBoxResult.Yes)
                {
                    _buildingAccessRequestService.ApproveRequest(request.Id);
                    // Treba napraviti ViewModel za ovo
                    int index = AccessRequests.IndexOf(request);
                    if (index >= 0)
                    {
                        var updatedRequest = new BuildingAccessRequestDto
                        {
                            Id = request.Id,
                            ResidentName = request.ResidentName,
                            ResidentSurname = request.ResidentSurname,
                            Street = request.Street,
                            StreetNumber = request.StreetNumber,
                            NeighborhoodName = request.NeighborhoodName,
                            CityName = request.CityName,
                            CountryName = request.CountryName,
                            ApartmentNumber = request.ApartmentNumber,
                            CreatedAt = request.CreatedAt,
                            Status = "Approved",
                            RejectionReason = request.RejectionReason
                        };
                        AccessRequests[index] = updatedRequest;
                    }
                }
            }
        }

        private void Reject_Request_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BuildingAccessRequestDto request)
            {
                MessageBoxResult dialog = MessageBox.Show($"Are you sure you want to reject the access request from {request.ResidentName} {request.ResidentSurname}?", 
                    "Confirm Rejection", MessageBoxButton.YesNo);
                if (dialog == MessageBoxResult.Yes)
                {
                    string rejectionReason = "Your access request has been rejected.";
                    _buildingAccessRequestService.RejectRequest(request.Id, rejectionReason);
                    // Treba napraviti ViewModel za ovo
                    int index = AccessRequests.IndexOf(request);
                    if (index >= 0)
                    {
                        var updatedRequest = new BuildingAccessRequestDto
                        {
                            Id = request.Id,
                            ResidentName = request.ResidentName,
                            ResidentSurname = request.ResidentSurname,
                            Street = request.Street,
                            StreetNumber = request.StreetNumber,
                            NeighborhoodName = request.NeighborhoodName,
                            CityName = request.CityName,
                            CountryName = request.CountryName,
                            ApartmentNumber = request.ApartmentNumber,
                            CreatedAt = request.CreatedAt,
                            Status = "Rejected",
                            RejectionReason = rejectionReason
                        };
                        AccessRequests[index] = updatedRequest;
                    }
                }
            }
        }
    }
}
