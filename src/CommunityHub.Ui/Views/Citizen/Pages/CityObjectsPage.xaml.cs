using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class CityObjectsPage : Page
    {
        public CityObjectsPage(long userId)
        {
            InitializeComponent();

            var cityObjectService = App.ServiceProvider.GetRequiredService<ICityObjectService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();

            DataContext = new CityObjectsViewModel(cityObjectService, citizenService, userId);
        }
    }
}