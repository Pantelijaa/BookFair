
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

using CommunityHub.Ui.ViewModels.Manager;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for ManageAccessRequestsPage.xaml
    /// </summary>
    public partial class ManageAccessRequestsPage : Page
    {
        public ManageAccessRequestsPage()
        {
            InitializeComponent();
            this.DataContext = App.ServiceProvider.GetRequiredService<ManageAccessRequestsViewModel>();
        }
    }
}
