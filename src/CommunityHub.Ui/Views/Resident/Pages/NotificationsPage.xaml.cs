using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Resident.Pages
{
    /// <summary>
    /// Spec 2.4: Prikaz obaveštenja koja stanar prima kada neko odabere termine iz njegovog oglasa.
    /// </summary>
    public partial class NotificationsPage : Page
    {
        public NotificationsPage(long userId)
        {
            InitializeComponent();

            var notifService = App.ServiceProvider.GetRequiredService<IAdvertisementNotificationService>();
            var adService = App.ServiceProvider.GetRequiredService<IAdvertisementService>();

            var vm = new NotificationsViewModel(notifService, adService, userId);
            DataContext = vm;

            // Ažuriraj badge u HomeWindow-u
            if (System.Windows.Window.GetWindow(this) is HomeWindow hw)
                hw.RefreshNotificationBadge();
        }
    }
}
