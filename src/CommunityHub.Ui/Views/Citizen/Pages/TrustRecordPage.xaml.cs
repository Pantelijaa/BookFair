using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class TrustRecordPage : Page
    {
        public TrustRecordPage(long userId)
        {
            InitializeComponent();
            var trustService = App.ServiceProvider.GetRequiredService<ITrustRecordService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            DataContext = new TrustRecordViewModel(trustService, citizenService, userId);
        }
    }
}