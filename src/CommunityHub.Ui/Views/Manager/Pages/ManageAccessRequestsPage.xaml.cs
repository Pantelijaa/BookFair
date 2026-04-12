using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
    }
}
