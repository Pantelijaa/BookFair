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

        /// <summary>Označava selektovano obaveštenje kao pročitano.</summary>
        public ICommand MarkReadCommand { get; }

        /// <summary>Označava SVA obaveštenja kao pročitana.</summary>
        public ICommand MarkAllReadCommand { get; }

        public ICommand RefreshCommand { get; }

        public NotificationsViewModel(IAdvertisementNotificationService notificationService, long residentId)
        {
            _notificationService = notificationService;
            _residentId = residentId;

            MarkReadCommand = new RelayCommand(
                param => MarkRead(param),
                param => param != null);

            MarkAllReadCommand = new RelayCommand(
                _ => MarkAllRead(),
                _ => Notifications.Count > 0);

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