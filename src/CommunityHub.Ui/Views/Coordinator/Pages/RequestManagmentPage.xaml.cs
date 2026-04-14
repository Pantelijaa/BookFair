using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

        public ObservableCollection<DistrictAccessRequest> Requests { get; set; }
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
            
        }

        private void ApplyFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
