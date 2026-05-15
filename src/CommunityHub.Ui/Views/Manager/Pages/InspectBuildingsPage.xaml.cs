using CommunityHub.Ui.ViewModels.Manager;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Dtos;


namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for InspectBuildingsPage.xaml
    /// </summary>
    public partial class InspectBuildingsPage : Page
    {
        private readonly InspectBuildingsViewModel _viewModel;

        public InspectBuildingsPage(InspectBuildingsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel;
        }

        private void RoomCalendar_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Calendar calendar && calendar.DataContext is SharedRoomDto sharedRoom)
            {
                calendar.BlackoutDates.Clear();
                foreach (var booking in sharedRoom.Bookings)
                {
                    if (DateTime.TryParse(booking.StartDate, out DateTime start) && DateTime.TryParse(booking.EndDate, out DateTime end))
                    {
                        calendar.BlackoutDates.Add(new CalendarDateRange(start, end));
                    }
                }
            }
        }

        public void InitializeData(long buildingId)
        {
            _viewModel.SelectedBuilding = _viewModel.Buildings.FirstOrDefault(b => b.Id == buildingId) ?? _viewModel.Buildings.FirstOrDefault();
        }
    }
}
