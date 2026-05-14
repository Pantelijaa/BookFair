using CommunityHub.Ui.ViewModels.Manager;
using System.Windows.Controls;


namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AddSharedRoomPage.xaml
    /// </summary>
    public partial class AddSharedRoomPage : Page
    {

        private readonly AddSharedRoomViewModel _viewModel;

        public AddSharedRoomPage(AddSharedRoomViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel;
        }


        public void InitializeData(long buildingId)
        {
            _viewModel.SelectedBuilding = _viewModel.Buildings.FirstOrDefault(b => b.Id == buildingId) ?? _viewModel.Buildings.FirstOrDefault();
        }
    }
}
