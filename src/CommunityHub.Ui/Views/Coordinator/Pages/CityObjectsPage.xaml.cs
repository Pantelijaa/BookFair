using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    public partial class CityObjects : Page, IDemoPage
    {
        public CityObjects(long userId)
        {
            InitializeComponent();

            var cityObjectService = App.ServiceProvider.GetRequiredService<ICityObjectService>();
            var reservationService = App.ServiceProvider.GetRequiredService<ICityObjectReservationService>();
            DataContext = new CityObjectsPageViewModel(cityObjectService, reservationService, userId);
        }
        public async Task StartSimulationAsync(CancellationToken ct)
        {
            // Step 1: Highlight the first city object
            await Task.Delay(500, ct);
            bool hasItems = false;

            Dispatcher.Invoke(() => {
                if (CityObjectsDataGrid.Items.Count > 0)
                {
                    CityObjectsDataGrid.SelectedIndex = 0;
                    CityObjectsDataGrid.ScrollIntoView(CityObjectsDataGrid.SelectedItem);
                    hasItems = true;
                }
            });

            if (!hasItems) return;

            // Step 2: Trigger the normal command. 
            // This will open the dialog, and the dialog will handle its own automation!
            await Task.Delay(1000, ct);
            Dispatcher.Invoke(() =>
            {
                if (DataContext is CityObjectsPageViewModel vm)
                {
                    if (vm.ReserveCommand != null && vm.ReserveCommand.CanExecute(null))
                    {
                        vm.ReserveCommand.Execute(null);
                    }
                }
            });

            // Keep waiting here until the manual "Next Step" button advances the demo
            await Task.Delay(1000, ct);
        }
    }
}
