using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class EventsPage : Page
    {
        private static readonly Regex _numberOnly = new(@"^\d+$");
        private EventsViewModel Vm => (EventsViewModel)DataContext;

        public EventsPage(long userId)
        {
            InitializeComponent();
            var eventService = App.ServiceProvider.GetRequiredService<IEventService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            DataContext = new EventsViewModel(eventService, citizenService, userId);
        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberOnly.IsMatch(e.Text);
        }

        private void CreateEventButton_Click(object sender, RoutedEventArgs e)
        {
            Vm.CreateEventCommand.Execute(null);
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedIds = Vm.ItemStatuses
                .Where(i => i.IsSelected && !i.IsTaken)
                .Select(i => i.Id)
                .ToList();

            Vm.SubmitApplication(selectedIds);
        }

        private void RecordAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is VolunteerAttendanceDto vol)
                Vm.RecordAttendanceCommand.Execute(vol);
        }
    }
}