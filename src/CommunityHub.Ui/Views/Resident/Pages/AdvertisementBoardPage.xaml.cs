using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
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

namespace CommunityHub.Ui.Views.Resident.Pages
{
    /// <summary>
    /// Interaction logic for AdvertisementBoardPage.xaml
    /// </summary>
    public partial class AdvertisementBoardPage : Page
    {
        private readonly AdvertisementBoardViewModel _viewModel;
        public AdvertisementBoardPage(AdvertisementBoardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.OpenCreateAdRequested += OpenCreateAdWindow;
        }

        private void OpenCreateAdWindow(long buildingId)
        {
            var service = App.ServiceProvider.GetRequiredService<IAdvertisementService>();
            var session = App.ServiceProvider.GetRequiredService<ICurrentUserSession>();

            var window = new CreateAdvertisementWindow(service, session, buildingId)
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = window.ShowDialog();
            if (result == true)
                _viewModel.RefreshAds();   // osvjezi listu kada je oglas kreiran
        }


    }
}
