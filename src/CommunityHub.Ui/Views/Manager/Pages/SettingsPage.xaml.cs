using System.Windows;
using System.Windows.Controls;
using CommunityHub.Ui.ViewModels.Manager;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    public partial class SettingsPage : Page
    {
        public SettingsPage(SettingsPageViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}