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
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Manager;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for InspectBuildingsPage.xaml
    /// </summary>
    public partial class InspectBuildingsPage : Page
    {
        private readonly IBuildingService _buildingService;
        private readonly IBuildingMembershipService _membershipService;

        public InspectBuildingsPage()
        {
            InitializeComponent();
            _buildingService = App.ServiceProvider.GetRequiredService<IBuildingService>();
            _membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();
            this.Loaded += InspectBuildingsPage_Loaded;
        }

        private void InspectBuildingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
                return;

            var parentWindow = (HomeWindow)Window.GetWindow(this);
            if (parentWindow != null)
            {
                long managerId = parentWindow._userId;
                this.DataContext = new InspectBuildingsViewModel(_buildingService, _membershipService, managerId);
            }
        }
    }
}
