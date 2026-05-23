using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    public partial class SharedRoomsPage : Page
    {
        public SharedRoomsPage(long userId)
        {
            InitializeComponent();

            var roomService = App.ServiceProvider.GetRequiredService<ISharedRoomService>();
            var requestService = App.ServiceProvider.GetRequiredService<ISharedRoomBookingRequestService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();

            DataContext = new SharedRoomsViewModel(roomService, requestService, membershipService, userId);
        }
    }
}
