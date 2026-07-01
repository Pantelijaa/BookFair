using System;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace CommunityHub.Ui.Services
{
    public class BackendExceptionHandler : IBackendExceptionHandler
    {
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;
        private readonly ILogger<BackendExceptionHandler> _logger;

        public BackendExceptionHandler(
            IPopupService popupService,
            ITranslationService translationService,
            ILogger<BackendExceptionHandler> logger)
        {
            _popupService = popupService;
            _translationService = translationService;
            _logger = logger;
        }

        public void Execute(Action action, Action? rollback = null)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                HandleFailure(ex, rollback);
            }
        }

        public T? Execute<T>(Func<T> action, Action? rollback = null)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                HandleFailure(ex, rollback);
                return default;
            }
        }

        public void HandleUnhandled(Exception exception)
        {
            HandleFailure(exception, rollback: null);
        }

        private void HandleFailure(Exception ex, Action? rollback)
        {
            _logger.LogError(ex, "Backend call failed: {Message}", ex.Message);
            try
            {
                rollback?.Invoke();
            }
            catch (Exception rollbackEx)
            {
                _logger.LogError(rollbackEx, "Rollback action itself threw.");
            }

            string message = ResolveMessage(ex);
            _popupService.ShowToast(message, durationSeconds: 3.0, kind: ToastKind.Error);
        }

        public string ResolveMessage(Exception exception)
        {
            return exception switch
            {
                UnauthorizedAccessException => _translationService["ErrorUnauthorized"],
                NullReferenceException => !string.IsNullOrWhiteSpace(exception.Message)
                    ? exception.Message
                    : _translationService["ErrorGeneric"],
                InvalidOperationException => !string.IsNullOrWhiteSpace(exception.Message)
                    ? exception.Message
                    : _translationService["ErrorGeneric"],
                ArgumentException => !string.IsNullOrWhiteSpace(exception.Message)
                    ? exception.Message
                    : _translationService["ErrorGeneric"],
                TimeoutException => _translationService["ErrorTimeout"],
                _ => _translationService["ErrorGeneric"],
            };
        }
    }
}
