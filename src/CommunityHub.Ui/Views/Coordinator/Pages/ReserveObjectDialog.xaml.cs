using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    public partial class ReserveObjectDialog : Window
    {
        public ReserveObjectDialog(ICityObjectReservationService reservationService, CityObjectDto cityObject)
        {
            InitializeComponent();
            var viewModel = new ReserveObjectDialogViewModel(reservationService, cityObject);
            DataContext = viewModel;

            // NEW: If the application is in Demo Mode, automatically trigger the input automation script
            if (HomeWindow.IsDemoActive)
            {
                // We run this using a Loaded handler to ensure the window is fully drawn on screen first
                this.Loaded += async (s, e) => await RunDialogDemoSimulationAsync(viewModel);
            }
        }

        private async Task RunDialogDemoSimulationAsync(ReserveObjectDialogViewModel vm)
        {
            try
            {
                // 1. Wait a moment so the user can visually see the dialog pop up empty
                await Task.Delay(800);

                // 2. Automate inputting data properties on the ViewModel
                vm.StartDate = DateTime.Now.AddDays(2);
                vm.EndDate = DateTime.Now.AddDays(5);

                // 3. Pause briefly so the user can see the dates populate inside the DatePickers
                await Task.Delay(1200);

                // 4. Programmatically invoke the click action linked to the "Zakaži" button
                if (vm.ScheduleCommand != null && vm.ScheduleCommand.CanExecute(null))
                {
                    vm.ScheduleCommand.Execute(null);
                }

                // 5. Dismiss the modal smoothly to return control back to the main layout
                this.Close();
            }
            catch (Exception)
            {
                // Fallback safe close so the demo sequence doesn't get deadlocked if an error occurs
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}