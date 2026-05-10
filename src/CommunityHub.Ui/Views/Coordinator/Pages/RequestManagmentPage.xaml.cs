using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for RequestManagmentPage.xaml
    /// </summary>
    public partial class RequestManagmentPage : Page, INotifyPropertyChanged
    {
        private readonly long _coordinatorId;
        private readonly IDistrictAccessRequestService _requestService;
        private readonly IMapper _mapper;
        private ObservableCollection<DistrictAccessRequestDto> _requests;

        public ObservableCollection<DistrictAccessRequestDto> Requests
        {
            get { return _requests; }
            set
            {
                if (_requests != value)
                {
                    _requests = value;
                    OnPropertyChanged(nameof(Requests));
                }
            }
        }

        virtual protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public RequestManagmentPage(long coordinatorId)
        {
            InitializeComponent();
            _coordinatorId = coordinatorId;
            _requestService = ServiceProviderServiceExtensions.GetRequiredService<IDistrictAccessRequestService>(App.ServiceProvider);
            _mapper = ServiceProviderServiceExtensions.GetRequiredService<IMapper>(App.ServiceProvider);
            
            DataContext = this;
            LoadRequests();
        }

        private void LoadRequests()
        {
            var selectedStatus = (StatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            var selectedSort = (SortOrderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var sortOrder = selectedSort == "Oldest First" ? "asc" : "desc";

            var requests = _requestService.GetAll(_coordinatorId, selectedStatus, sortOrder);
            Requests = new ObservableCollection<DistrictAccessRequestDto>(requests);
        }

        private void ApplyFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if(RequestsDataGrid.SelectedItem is DistrictAccessRequestDto selectedRequest)
            {
                if(selectedRequest.Status == "Approved")
                {
                    MessageBox.Show("Once approved a request cant be rejected.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var reasonDialog = new RejectionReasonDialog();
                if (reasonDialog.ShowDialog() == true)
                {
                    var reason = reasonDialog.RejectionReason;
                    _requestService.Reject(selectedRequest.Id, reason);
                    LoadRequests();
                }
                LoadRequests();
            }
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            if(RequestsDataGrid.SelectedItem is DistrictAccessRequestDto selectedRequest)
            {
                if(selectedRequest.Status != "Pending")
                {
                    MessageBox.Show("Only pending requests can be approved.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _requestService.Approve(selectedRequest.Id);
                LoadRequests();
            }
        }
    }
}
