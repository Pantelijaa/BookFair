using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Manager;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        private readonly HomePageViewModel _viewModel;
        private readonly INavigationService _navigationService;

        public HomePage(HomePageViewModel viewModel, INavigationService navigationService)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _navigationService = navigationService;
            this.DataContext = _viewModel;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(AddBuildingPage));
        }

        private void ManageAccessRequests_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(ManageAccessRequestsPage));
        }

        private void InspectBuildings_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(InspectBuildingsPage));
        }

        private void Meetings_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(AssemblyPage));
        }

        private void Problems_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(ProblemPage));
        }

        private void BuildingCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is BuildingCardViewModel config)
            {
                long buildingId = config.BuildingId;

                _navigationService.NavigateToWithData<InspectBuildingsPage, long>(
                    (page, id) => page.InitializeData(id),
                    buildingId
                );
            }
        }
    }
}
