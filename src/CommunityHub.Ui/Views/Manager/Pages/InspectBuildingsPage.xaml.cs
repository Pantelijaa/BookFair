using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Manager;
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

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for InspectBuildingsPage.xaml
    /// </summary>
    public partial class InspectBuildingsPage : Page
    {
        private readonly InspectBuildingsViewModel _viewModel;

        public InspectBuildingsPage(InspectBuildingsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel;
        }

        public void InitializeData(long buildingId)
        {
            _viewModel.SelectedBuilding = _viewModel.Buildings.FirstOrDefault(b => b.Id == buildingId) ?? _viewModel.Buildings.FirstOrDefault();
        }
    }
}
