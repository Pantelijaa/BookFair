using System.Windows.Input;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base; 

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class SettingsPageViewModel : ViewModelBase
    {
        private readonly ICurrentUserSession _userSession;
        private readonly IThemeService _themeService;

        private string _managerName;
        public string ManagerName
        {
            get => _managerName;
            set => SetProperty(ref _managerName, value);
        }

        public ICommand SetLightThemeCommand { get; }
        public ICommand SetDarkThemeCommand { get; }

        public SettingsPageViewModel(ICurrentUserSession userSession , IThemeService themeService)
        {
            _userSession = userSession;
            _themeService = themeService;

            ManagerName = _userSession.FullName;

            SetLightThemeCommand = new RelayCommand(_ => _themeService.SetTheme("Light"));
            SetDarkThemeCommand = new RelayCommand(_ => _themeService.SetTheme("Dark"));
        }
    }
}