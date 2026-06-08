using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    public partial class CityObjects : Page
    {
        public CityObjects(long userId)
        {
            InitializeComponent();

            var cityObjectService = App.ServiceProvider.GetRequiredService<ICityObjectService>();
            var reservationService = App.ServiceProvider.GetRequiredService<ICityObjectReservationService>();
            DataContext = new CityObjectsPageViewModel(cityObjectService, reservationService, userId);
        }
    }
}
