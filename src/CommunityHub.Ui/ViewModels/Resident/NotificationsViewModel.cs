using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// Spec 2.4: "Stanar prima obaveštenje kada neko odabere termine iz njegovog oglasa."
    /// Prikazuje nepročitana obaveštenja i omogućava označavanje kao pročitano.
    /// </summary>
    public class NotificationsViewModel : ViewModelBase
    {
        private readonly IAdvertisementNotificationService _notificationService;
        private readonly IAdvertisementService _adService;
        private readonly long _residentId;

        public ObservableCollection<AdvertisementNotificationDto> Notifications { get; } = new();

        private AdvertisementNotificationDto? _selectedNotification;
        public AdvertisementNotificationDto? SelectedNotification
        {
            get => _selectedNotification;
            set
            {
                SetProperty(ref _selectedNotification, value);
                OnPropertyChanged(nameof(CanMarkRead));
            }
        }

        private bool _hasNoNotifications;
        public bool HasNoNotifications
        {
            get => _hasNoNotifications;
            set => SetProperty(ref _hasNoNotifications, value);
        }

        public bool CanMarkRead => SelectedNotification != null;

        // ── Komande ───────────────────────────────────────────────────────

        /// <summary>
        /// Spec 2.6: Klik na notifikaciju.
        /// Ako je SourceAdId popunjen → otvori BookHelpWindow (spec 2.6).
        /// Inače samo označi kao pročitano (spec 2.4).
        /// CommandParameter = AdvertisementNotificationDto objekat.
        /// </summary>
        public ICommand NotificationClickCommand { get; }
        public ICommand MarkAllReadCommand { get; }
        public ICommand MarkReadCommand { get; }
        public ICommand RefreshCommand { get; }

        public NotificationsViewModel(IAdvertisementNotificationService notificationService, IAdvertisementService adService, long residentId)
        {
            _notificationService = notificationService;
            _adService = adService;
            _residentId = residentId;

            NotificationClickCommand = new RelayCommand(
                param => HandleNotificationClick(param),
                param => param != null);

            MarkAllReadCommand = new RelayCommand(
                _ => MarkAllRead(),
                _ => Notifications.Count > 0);

            MarkReadCommand = new RelayCommand(
                param => MarkReadAndRefresh(((AdvertisementNotificationDto)param!).Id),
                param => param != null);

            RefreshCommand = new RelayCommand(_ => Load());

            Load();
        }

        // ── Metode ────────────────────────────────────────────────────────

        public void Load()
        {
            var list = _notificationService.GetUnread(_residentId);
            Notifications.Clear();
            foreach (var n in list)
                Notifications.Add(n);

            HasNoNotifications = Notifications.Count == 0;
        }

        // ── Spec 2.6: Obrada klika na obaveštenje ────────────────────────────
        private void HandleNotificationClick(object? param)
        {
            if (param is not AdvertisementNotificationDto notification) return;

            // Spec 2.6: "Klikom na obaveštenje se otvara prikaz slobodnih termina
            //            podudarnog oglasa koji se pojavio."
            if (notification.IsMatchingAdNotification && notification.SourceAdId.HasValue)
            {
                OpenBookHelpWindow(notification);
            }

            // Uvijek označi kao pročitano (bez obzira na tip)
            MarkReadAndRefresh(notification.Id);
        }

        // Spec 2.6: Otvara BookHelpWindow direktno na koraku B (slobodne termine)
        // bookHelpWindow prima myAdId = SourceAdId (moj oglas koji je čekao na matching)
        // BookHelpWindow interno poziva GetAvailableTimeSlotsForMatchingAd(targetAdId, myAdId)
        //   → targetAdId = notification.AdvertisementId (novi matching oglas)
        //   → myAdId = notification.SourceAdId (moj oglas)
        private void OpenBookHelpWindow(AdvertisementNotificationDto notification)
        {
            try
            {
                // BookHelpWindow(adService, myAdId) — prikazuje KORAK A (odabir matching oglasa)
                // ali pošto mi je matching oglas već poznat iz notifikacije,
                // preskačemo Korak A i direktno idemo na Korak B.
                // KAKO: kreiramo BookHelpWindow s myAdId=sourceAdId, a zatim
                //       PROGRAMSKI selektujemo targetAd i skočimo na timeslotove.

                var window = new Views.Resident.Windows.BookHelpWindow(_adService,
                    myAdId: notification.SourceAdId!.Value);

                // Spec 2.6: "otvara prikaz slobodnih termina podudarnog oglasa"
                // Direktno skačemo na Korak B za konkretni oglas iz notifikacije
                window.ViewModel.JumpToTimeslots(notification.AdvertisementId);

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri otvaranju prozora za zakazivanje: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        //ne koristi se 
        private void MarkRead(object? param)
        {
            if (param is not long id) return;

            try
            {
                _notificationService.MarkAsRead(id);
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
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