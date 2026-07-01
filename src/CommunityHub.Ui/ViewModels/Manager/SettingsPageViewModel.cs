using System.Windows.Input;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views;
using CommunityHub.Ui.Views.Manager;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class SettingsPageViewModel : ViewModelBase
    {
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IThemeService _themeService;
        private readonly ITranslationService _translationService;
        private readonly IWindowService _windowService;
        private readonly IPopupService _popupService;


        private string _managerName;
        public string ManagerName
        {
            get => _managerName;
            set => SetProperty(ref _managerName, value);
        }

        public ICommand SerbianLanguageCommand { get; }
        public ICommand EnglishLanguageCommand { get; }
        public ICommand SetLightThemeCommand { get; }
        public ICommand SetDarkThemeCommand { get; }
        public ICommand LogoutCommand { get; }

        public SettingsPageViewModel(ICurrentUserSession currentUserSession , IThemeService themeService, ITranslationService translationService, IWindowService windowService, IPopupService popupService)
        {
            _currentUserSession = currentUserSession;
            _themeService = themeService;
            _translationService = translationService;
            _windowService = windowService;
            _popupService = popupService;

            ManagerName = _currentUserSession.FullName;

            SerbianLanguageCommand = new RelayCommand(_ => _translationService.ChangeLanguage("sr-RS"));
            EnglishLanguageCommand = new RelayCommand(_ => _translationService.ChangeLanguage("en-US"));
            SetLightThemeCommand = new RelayCommand(_ => _themeService.SetTheme("Light"));
            SetDarkThemeCommand = new RelayCommand(_ => _themeService.SetTheme("Dark"));
            LogoutCommand = new RelayCommand(_ => LogoutUser());
        }

        private void LogoutUser()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmLogoutMessage"],
                _translationService["ConfirmLogoutTitle"]);

            if (!confirmed) return;

            _currentUserSession.Logout();

            HomeWindow? currentWindow = System.Windows.Application.Current.Windows.OfType<HomeWindow>().FirstOrDefault();

            _windowService.ShowWindow<LogInForm>();

            if (currentWindow != null)
            {
                _windowService.CloseWindow(currentWindow);
            }
        }
    }
}