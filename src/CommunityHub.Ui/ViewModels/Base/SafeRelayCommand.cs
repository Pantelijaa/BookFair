using System;
using System.Windows.Input;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Base
{
    public class SafeRelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;
        private readonly Action<object?>? _rollback;
        private readonly IBackendExceptionHandler _exceptionHandler;

        public SafeRelayCommand(
            IBackendExceptionHandler exceptionHandler,
            Action<object?> execute,
            Predicate<object?>? canExecute = null,
            Action<object?>? rollback = null)
        {
            _exceptionHandler = exceptionHandler ?? throw new ArgumentNullException(nameof(exceptionHandler));
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
            _rollback = rollback;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object? parameter)
        {
            _exceptionHandler.Execute(
                () => _execute(parameter),
                () => _rollback?.Invoke(parameter));
        }
    }
}
