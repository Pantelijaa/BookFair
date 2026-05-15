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
using CommunityHub.Ui.ViewModels.Coordinator;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for DistrictMembershipPage.xaml
    /// </summary>
    public partial class DistrictMembershipPage : Page
    {
        public DistrictMembershipPage(long coordinatorId)
        {
            InitializeComponent();
            var membershipService = App.ServiceProvider.GetRequiredService<IDistrictMembershipService>();
            this.DataContext = new DistrictMembershipViewModel(membershipService, coordinatorId);
        }

        private void MembershipsDataGrid_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateEmptyMessage();
        }

        private void MembershipsDataGrid_TargetUpdated(object sender, System.Windows.Data.DataTransferEventArgs e)
        {
            UpdateEmptyMessage();
        }

        private void UpdateEmptyMessage()
        {
            if (MembershipsDataGrid == null || this.DataContext is not DistrictMembershipViewModel viewModel)
                return;

            EmptyMessageTextBlock.Visibility = (viewModel.Memberships?.Count == 0)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
