using System;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface IPopupService
    {
        bool Confirm(string message, string? title = null);
        void ShowToast(string message, double durationSeconds = 3.0, ToastKind kind = ToastKind.Error);
        event EventHandler<ToastRequestedEventArgs>? ToastRequested;
    }

    public enum ToastKind
    {
        Error,
        Warning,
        Info,
        Success
    }

    public class ToastRequestedEventArgs : EventArgs
    {
        public string Message { get; }
        public double DurationSeconds { get; }
        public ToastKind Kind { get; }

        public ToastRequestedEventArgs(string message, double durationSeconds, ToastKind kind)
        {
            Message = message;
            DurationSeconds = durationSeconds;
            Kind = kind;
        }
    }
}
