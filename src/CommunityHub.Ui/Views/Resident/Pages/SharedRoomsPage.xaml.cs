using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    public partial class SharedRoomsPage : Page
    {
        private SharedRoomsViewModel _vm = null!;

        public SharedRoomsPage(long userId)
        {
            InitializeComponent();

            var roomService = App.ServiceProvider.GetRequiredService<ISharedRoomService>();
            var membershipService = App.ServiceProvider.GetRequiredService<IBuildingMembershipService>();

            _vm = new SharedRoomsViewModel(roomService, membershipService, userId);
            DataContext = _vm;
        }

        // "Zatraži iznajmljivanje" – navigira na BookSharedRoomPage za odabranu prostoriju
        private void RoomRequestButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not SharedRoomDto room) return;

            NavigationService?.Navigate(new BookSharedRoomPage(room, _vm.UserId));
        }

        // Navigacija ka "Moji zahtevi za iznajmljivanje"
        private void MyRentalRequestsButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null)
                NavigationService.Navigate(new MySharedRoomRequestsPage(_vm.UserId));
        }
    }
}