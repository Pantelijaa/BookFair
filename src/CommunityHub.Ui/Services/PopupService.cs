using System;
using System.Linq;
using System.Windows;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.Views.Manager.Windows;

namespace CommunityHub.Ui.Services
{
    public class PopupService : IPopupService
    {
        private readonly ITranslationService _translationService;

        public event EventHandler<ToastRequestedEventArgs>? ToastRequested;

        public PopupService(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        public bool Confirm(string message, string? title = null)
        {
            var dialog = new ConfirmDialogWindow(
                message,
                title ?? _translationService["ConfirmDialogDefaultTitle"]);

            Window? owner = System.Windows.Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive)
                ?? System.Windows.Application.Current.MainWindow;

            if (owner != null && owner != dialog)
            {
                dialog.Owner = owner;
            }

            return dialog.ShowDialog() == true;
        }

        public void ShowToast(string message, double durationSeconds = 3.0, ToastKind kind = ToastKind.Error)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                ToastRequested?.Invoke(this, new ToastRequestedEventArgs(message, durationSeconds, kind));
            });
        }
    }
}
