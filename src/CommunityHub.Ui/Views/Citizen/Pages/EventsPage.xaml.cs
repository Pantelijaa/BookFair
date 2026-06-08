using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        private static readonly List<string> StatusOptions = new()
        {
            "Svi", "Preparation", "Scheduled", "Cancelled", "Finished"
        };

        // Lista stavki u formi za kreiranje
        private ObservableCollection<string> _formItems = new();

        public EventsPage(long userId)
        {
            InitializeComponent();
            var eventService = App.ServiceProvider.GetRequiredService<IEventService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();

            // Set DataContext first
            DataContext = new EventsViewModel(eventService, citizenService, userId);

            // Setup ComboBox after DataContext
            cmbStatusFilter.ItemsSource = StatusOptions;
            cmbStatusFilter.SelectedIndex = 0;  // Select "Svi"
            cmbStatusFilter.SelectionChanged += cmbStatusFilter_SelectionChanged;

            lstItems.ItemsSource = _formItems;
            SyncItemsToViewModel();
        }

        // ---- Filter po statusu ----
        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStatusFilter.SelectedItem is string selected)
                Vm.StatusFilter = selected;
        }
        private void ShowCreateFormButton_Click(object sender, RoutedEventArgs e)
        {
            pnlCreateForm.Visibility = Visibility.Visible;
            _formItems.Clear();
            SyncItemsToViewModel();
        }
        private void HideCreateFormButton_Click(object sender, RoutedEventArgs e) =>
            pnlCreateForm.Visibility = Visibility.Collapsed;

        // ---- Numeric stepper ----
        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
            => e.Handled = !_numberOnly.IsMatch(e.Text);

        private void IncrementVolunteers_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(MinVolunteersBox.Text, out int v))
                Vm.Form.MinVolunteers = v + 1;
            else
                Vm.Form.MinVolunteers = 1;
        }
        private void DecrementVolunteers_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(MinVolunteersBox.Text, out int v) && v > 1)
                Vm.Form.MinVolunteers = v - 1;
        }

        // ---- Item lista ----
        private void AddItem_Click(object sender, RoutedEventArgs e) => AddItem();
        private void txtNewItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) AddItem();
        }
        private void AddItem()
        {
            var item = txtNewItem.Text.Trim();
            if (string.IsNullOrEmpty(item)) return;
            _formItems.Add(item);
            txtNewItem.Clear();
            SyncItemsToViewModel();
        }
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string item)
            {
                _formItems.Remove(item);
                SyncItemsToViewModel();
            }
        }
        private void SyncItemsToViewModel()
        {
            // ViewModel expects comma-separated string
            Vm.Form.RequiredItems = string.Join(",", _formItems);
        }

        // ---- Kreiranje ----
        private void CreateEventButton_Click(object sender, RoutedEventArgs e)
        {
            SyncItemsToViewModel();
            Vm.CreateEventCommand.Execute(null);
            if (string.IsNullOrEmpty(Vm.ErrorMessage))
            {
                pnlCreateForm.Visibility = Visibility.Collapsed;
                _formItems.Clear();
            }
        }

        // ---- Prijava volontera ----
        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedIds = Vm.ItemStatuses
                .Where(i => i.IsSelected && !i.IsTaken)
                .Select(i => i.Id)
                .ToList();
            Vm.SubmitApplication(selectedIds);
        }

        // ---- Evidencija prisustva ----
        private void RecordAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is VolunteerAttendanceDto vol)
                Vm.RecordAttendanceCommand.Execute(vol);
        }
    }
}
