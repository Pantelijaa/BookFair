using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Resident;
using System.Windows;

namespace CommunityHub.Ui.Views.Resident.Windows
{
    public partial class MyAdBookingsWindow : Window
    {
        public MyAdBookingsWindow(IAdvertisementService adService, long myAdId, string myAdDescription)
        {
            InitializeComponent();

            var viewModel = new MyAdBookingsViewModel(adService, myAdId, myAdDescription);
            DataContext = viewModel;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
             
    }
}