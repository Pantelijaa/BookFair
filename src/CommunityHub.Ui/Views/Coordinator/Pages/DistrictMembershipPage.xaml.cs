using System;
using System.Collections.Generic;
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
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for DistrictMembershipPage.xaml
    /// </summary>
    public partial class DistrictMembershipPage : Page, INotifyPropertyChanged
    {
        private readonly long _coordinatorId;
        private readonly IDistrictMembershipService _membershipService;
        private ObservableCollection<DistrictMembershipDto> _memberships;

        public ObservableCollection<DistrictMembershipDto> Memberships
        {
            get { return _memberships; }
            set
            {
                if (_memberships != value)
                {
                    _memberships = value;
                    OnPropertyChanged(nameof(Memberships));
                    UpdateEmptyMessage();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public DistrictMembershipPage(long coordinatorId)
        {
            InitializeComponent();
            _coordinatorId = coordinatorId;
            _membershipService = ServiceProviderServiceExtensions.GetRequiredService<IDistrictMembershipService>(App.ServiceProvider);

            DataContext = this;
            LoadMemberships();
        }

        private void LoadMemberships()
        {
            var memberships = _membershipService.GetDistrictMembershipsByCoordinatorId(_coordinatorId);
            Memberships = new ObservableCollection<DistrictMembershipDto>(memberships);
        }

        private void UpdateEmptyMessage()
        {
            if (MembershipsDataGrid == null)
                return;

            EmptyMessageTextBlock.Visibility = (_memberships?.Count == 0)
                ? System.Windows.Visibility.Visible
                : System.Windows.Visibility.Collapsed;
        }
    }
}
