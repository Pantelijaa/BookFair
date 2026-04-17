using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Manager;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        private readonly IBuildingService _buildingService;

        public HomePage()
        {
            InitializeComponent();
            _buildingService = App.ServiceProvider.GetRequiredService<IBuildingService>();
            this.Loaded += HomePage_Loaded;
        }

        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            var parentWindow = (HomeWindow)Window.GetWindow(this);
            if (parentWindow != null)
            {
                long managerId = parentWindow._userId;
                this.DataContext = new HomePageViewModel(_buildingService, managerId);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/Views/Manager/Pages/AddBuildingPage.xaml", UriKind.Relative));
        }

        private void BuildingCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is BuildingCardViewModel config)
            {
                var inspectPage = new InspectBuildingsPage();
                
                var parentWindow = (HomeWindow)Window.GetWindow(this);
                if (parentWindow != null)
                {
                    long managerId = parentWindow._userId;
                    var memService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();
                    inspectPage.DataContext = new InspectBuildingsViewModel(_buildingService, memService, managerId, config.BuildingId);
                }

                this.NavigationService.Navigate(inspectPage);
            }
        }
    }
}
