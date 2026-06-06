using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Manager;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for ScheduleAssemblyPage.xaml
    /// </summary>
    public partial class ScheduleAssemblyPage : Page
    {
        private readonly ScheduleAssemblyViewModel _viewModel;

        public ScheduleAssemblyPage(ScheduleAssemblyViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }

    }
}
