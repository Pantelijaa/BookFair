using System;
using System.Collections.Generic;
using System.Windows.Controls;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Views.Manager.Controls
{
    public partial class ToastHost : UserControl
    {
        private readonly Queue<ToastRequestedEventArgs> _queue = new();
        private bool _isShowingToast;
        private IPopupService? _popupService;

        public ToastHost()
        {
            InitializeComponent();
        }

        public void AttachTo(IPopupService popupService)
        {
            if (_popupService != null)
                _popupService.ToastRequested -= OnToastRequested;

            _popupService = popupService;
            _popupService.ToastRequested += OnToastRequested;
        }

        private void OnToastRequested(object? sender, ToastRequestedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                _queue.Enqueue(e);
                TryShowNext();
            });
        }

        private void TryShowNext()
        {
            if (_isShowingToast || _queue.Count == 0) return;

            _isShowingToast = true;
            var next = _queue.Dequeue();

            var toast = new ToastControl(next.Message, next.DurationSeconds, next.Kind);
            toast.Dismissed += Toast_Dismissed;

            ToastSlot.Content = toast;
            ToastSlot.IsHitTestVisible = true;
        }

        private void Toast_Dismissed(object? sender, EventArgs e)
        {
            if (sender is ToastControl toast)
                toast.Dismissed -= Toast_Dismissed;

            ToastSlot.Content = null;
            ToastSlot.IsHitTestVisible = false;
            _isShowingToast = false;
            TryShowNext();
        }
    }
}
