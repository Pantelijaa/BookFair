using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Resident.Windows;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class NotificationsViewModel : ViewModelBase
    {
        private readonly IAdvertisementNotificationService _notificationService;
        private readonly IAdvertisementService _adService;
        private readonly long _residentId;

        public ObservableCollection<AdvertisementNotificationDto> Notifications { get; } = new();

        private bool _hasNoNotifications;
        public bool HasNoNotifications
        {
            get => _hasNoNotifications;
            set => SetProperty(ref _hasNoNotifications, value);
        }

        // Spec 2.6: klik na "Zakaži pomoć" otvara BookHelpWindow s ispravnim myAdId
        public ICommand NotificationClickCommand { get; }

        // Klik na "Pročitano"
        public ICommand MarkReadCommand { get; }

        // "Označi sve kao pročitano"
        public ICommand MarkAllReadCommand { get; }

        public NotificationsViewModel(IAdvertisementNotificationService notificationService,
                                       IAdvertisementService adService,
                                       long residentId)
        {
            _notificationService = notificationService;
            _adService = adService;
            _residentId = residentId;

            NotificationClickCommand = new RelayCommand(
                param => HandleBookClick(param),
                param => param is AdvertisementNotificationDto n && n.IsMatchingAdNotification);

            MarkReadCommand = new RelayCommand(
                param => MarkReadAndRefresh(((AdvertisementNotificationDto)param!).Id),
                param => param != null);

            MarkAllReadCommand = new RelayCommand(
                _ => MarkAllRead(),
                _ => Notifications.Count > 0);

            Load();
        }

        public void Load()
        {
            var list = _notificationService.GetUnread(_residentId);
            Notifications.Clear();
            foreach (var n in list)
                Notifications.Add(n);
            HasNoNotifications = Notifications.Count == 0;
        }

        // Spec 2.6: "Klikom na obaveštenje se otvara prikaz slobodnih termina podudarnog oglasa."
        //
        // SourceAdId = MOJ oglas koji je čekao matching (npr. Petrov "Tražim selidbu")
        // AdvertisementId = NOVI matching oglas (npr. Jovanin "Nudim selidbu")
        private void HandleBookClick(object? param)
        {
            if (param is not AdvertisementNotificationDto n) return;
            if (!n.IsMatchingAdNotification || !n.SourceAdId.HasValue) return;

            try
            {
                var window = new BookHelpWindow(_adService, myAdId: n.SourceAdId.Value);
                window.ViewModel.JumpToTimeslots(n.AdvertisementId);

                window.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                window.ShowDialog();

                // Automatski označi kao pročitano nakon otvaranja
                MarkReadAndRefresh(n.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri otvaranju prozora: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkReadAndRefresh(long notificationId)
        {
            try
            {
                _notificationService.MarkAsRead(notificationId);
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkAllRead()
        {
            try
            {
                foreach (var n in Notifications.ToList())
                    _notificationService.MarkAsRead(n.Id);
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
