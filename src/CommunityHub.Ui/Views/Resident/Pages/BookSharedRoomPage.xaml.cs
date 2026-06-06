using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    /// <summary>
    /// Spec 2.5: Forma za kreiranje zahtjeva za iznajmljivanje odabrane prostorije.
    /// Navigira se iz SharedRoomsPage klikom na "Zatraži iznajmljivanje".
    /// </summary>
    public partial class BookSharedRoomPage : Page
    {
        public BookSharedRoomPage(SharedRoomDto room, long userId)
        {
            InitializeComponent();

            var requestService = App.ServiceProvider.GetRequiredService<ISharedRoomBookingRequestService>();

            var vm = new BookSharedRoomViewModel(requestService, room, userId);
            DataContext = vm;

            // Nakon uspješnog slanja – vrati se na listu prostorija
            vm.SubmitSucceeded += GoBack;
        }

        private void Breadcrumb_Click(object sender, MouseButtonEventArgs e)
            => GoBack();

        private void CancelButton_Click(object sender, RoutedEventArgs e)
            => GoBack();

        private void GoBack()
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }
    }
}