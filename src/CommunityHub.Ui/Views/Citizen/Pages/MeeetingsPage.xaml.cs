using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MeetingsPage : Page
    {
        public MeetingsPage(long userId)
        {
            InitializeComponent();

            // Izvlačimo servise iz DI kontejnera
            var meetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var votingService = App.ServiceProvider.GetRequiredService<IVotingService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            var tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();

            // Kreiramo ViewModel i dodeljujemo ga DataContext-u
            DataContext = new MeetingViewModel(meetingService, votingService, citizenService, tooltipHelpService, userId);
        }
    }
}