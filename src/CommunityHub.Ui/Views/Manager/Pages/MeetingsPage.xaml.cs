using System.Windows.Controls;
using CommunityHub.Ui.ViewModels.Manager;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for MeetingsPage.xaml
    /// </summary>
    public partial class MeetingsPage : Page
    {
        private readonly MeetingsViewModel _viewModel;

        public MeetingsPage(MeetingsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }
    }
}
