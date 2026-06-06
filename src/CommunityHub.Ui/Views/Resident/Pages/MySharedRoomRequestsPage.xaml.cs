using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    /// <summary>
    /// Spec 2.5: Prikaz stanarevih zahtjeva za iznajmljivanje zajedničkih prostorija.
    /// Omogućava otkazivanje i prihvatanje promene termina.
    /// </summary>
    public partial class MySharedRoomRequestsPage : Page
    {
        public MySharedRoomRequestsPage(long userId)
        {
            InitializeComponent();

            var requestService = App.ServiceProvider.GetRequiredService<ISharedRoomBookingRequestService>();
            DataContext = new MySharedRoomRequestsViewModel(requestService, userId);
        }
    }
}
