using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class TutorialListPage : Page
    {
        public TutorialListPage()
        {
            InitializeComponent();
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag && int.TryParse(tag, out int tutorialId))
            {
                NavigationService?.Navigate(new TutorialPlayerPage(tutorialId));
            }
        }

        private void lnkBackToHelp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new HelpPage());
        }
    }
}
