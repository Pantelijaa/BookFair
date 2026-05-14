using System.Windows.Controls;
using CommunityHub.Ui.ViewModels.Manager;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AdvertisementsPage.xaml
    /// </summary>
    public partial class AdvertisementsPage : Page
    {

        private readonly AdvertisementsViewModel _viewModel;

        public AdvertisementsPage(AdvertisementsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel;
        }
    }
}
