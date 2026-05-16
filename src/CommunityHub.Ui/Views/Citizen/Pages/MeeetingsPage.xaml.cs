using System;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MeetingsPage : Page
    {
        private MeetingViewModel Vm => (MeetingViewModel)DataContext;

        public MeetingsPage(long userId)
        {
            InitializeComponent();
            var meetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var votingService = App.ServiceProvider.GetRequiredService<IVotingService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            DataContext = new MeetingViewModel(meetingService, votingService, citizenService, userId);
        }

        // DatePicker doesn't bind DisplayDateStart/End well when the range changes dynamically,
        // so we re-clamp the selected date client-side if it falls outside the range.
        private void VoteDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Vm.SelectedMeeting == null || sender is not DatePicker dp || dp.SelectedDate == null)
                return;

            var selected = DateOnly.FromDateTime(dp.SelectedDate.Value);
            if (selected < Vm.SelectedMeeting.DateRangeStart)
                dp.SelectedDate = Vm.SelectedMeeting.DateRangeStart.ToDateTime(TimeOnly.MinValue);
            else if (selected > Vm.SelectedMeeting.DateRangeEnd)
                dp.SelectedDate = Vm.SelectedMeeting.DateRangeEnd.ToDateTime(TimeOnly.MinValue);
        }
    }
}