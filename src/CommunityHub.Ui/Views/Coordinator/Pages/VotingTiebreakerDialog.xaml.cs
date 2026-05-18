using System.Windows;
using CommunityHub.Ui.ViewModels.Coordinator;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for VotingTiebreakerDialog.xaml
    /// </summary>
    public partial class VotingTiebreakerDialog : Window
    {
        public VotingTiebreakerDialog(VotingTiebreakerDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
