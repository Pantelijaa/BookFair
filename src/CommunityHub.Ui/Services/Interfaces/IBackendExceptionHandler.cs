using System;

namespace CommunityHub.Ui.Services.Interfaces
{
    /// <summary>
    /// Central place that turns a backend/service exception into a user-facing toast
    /// and optionally rolls back whatever the UI already did before the call failed.
    /// </summary>
    public interface IBackendExceptionHandler
    {
        void Execute(Action action, Action? rollback = null);
        T? Execute<T>(Func<T> action, Action? rollback = null);
        string ResolveMessage(Exception exception);
        void HandleUnhandled(Exception exception);
    }
}
