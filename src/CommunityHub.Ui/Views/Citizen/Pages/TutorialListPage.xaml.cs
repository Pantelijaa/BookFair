using System.Windows.Controls;
using CommunityHub.Ui.ViewModels.Citizen;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class TutorialListPage : Page
    {
        public TutorialListPage()
        {
            InitializeComponent();
            var vm = new TutorialListViewModel();
            DataContext = vm;

            vm.PlayRequested += id => NavigationService?.Navigate(new TutorialPlayerPage(id));
            vm.BackToHelpRequested += () => NavigationService?.Navigate(new HelpPage());
        }
    }
}
