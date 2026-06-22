using System.Windows;
using System.Windows.Controls;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class HelpPage : Page
    {
        private readonly HelpViewModel _vm;

        public HelpPage()
        {
            InitializeComponent();
            var tooltipService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _vm = new HelpViewModel(tooltipService);
            DataContext = _vm;

            _vm.GoToTutorialsRequested += () => NavigationService?.Navigate(new TutorialListPage());
            _vm.RunWizardRequested += () =>
            {
                if (Window.GetWindow(this) is CommunityHub.Ui.Views.Citizen.HomeWindow hw)
                    hw.ShowOnboardingWizardPublic();
            };
        }
    }
}
