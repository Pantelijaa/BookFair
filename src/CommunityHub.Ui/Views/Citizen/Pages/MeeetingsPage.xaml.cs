using System;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MeetingsPage : Page
    {
        private MeetingViewModel Vm => (MeetingViewModel)DataContext;
        private readonly ITooltipHelpService _tooltipHelpService;

        public MeetingsPage(long userId)
        {
            InitializeComponent();
            var meetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var votingService = App.ServiceProvider.GetRequiredService<IVotingService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            DataContext = new MeetingViewModel(meetingService, votingService, citizenService, userId);

            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
            Unloaded += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;
            UpdateTooltipIcons();
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipIcons();

        private void UpdateTooltipIcons()
        {
            var vis = _tooltipHelpService.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            if (iconVoteHelp != null) iconVoteHelp.Visibility = vis;
        }

        // DatePicker doesn't bind DisplayDateStart/End well when the range changes dynamically,
        // so we re-clamp the selected date client-side if it falls outside the range.
        private void VoteDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Vm.SelectedMeeting == null || sender is not DatePicker dp || dp.SelectedDate == null)
                return;

            dp.SelectedDate = ClampToMeetingRange(
                dp.SelectedDate.Value,
                Vm.SelectedMeeting.DateRangeStart,
                Vm.SelectedMeeting.DateRangeEnd);
        }

        private static DateTime ClampToMeetingRange(DateTime date, DateOnly start, DateOnly end)
        {
            var selected = DateOnly.FromDateTime(date);
            if (selected < start) return start.ToDateTime(TimeOnly.MinValue);
            if (selected > end) return end.ToDateTime(TimeOnly.MinValue);
            return date;
        }
    }
}
