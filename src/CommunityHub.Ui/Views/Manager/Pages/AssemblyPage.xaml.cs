using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Manager;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AssemblyPage.xaml
    /// </summary>
    public partial class AssemblyPage : Page
    {
        private readonly AssemblyViewModel _viewModel;
        private readonly INavigationService _navigationService;

        public AssemblyPage(AssemblyViewModel viewModel, INavigationService navigationService)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _navigationService = navigationService;
            DataContext = _viewModel;
        }

        private void ScheduleButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo(typeof(ScheduleAssemblyPage));
        }
    }
}
