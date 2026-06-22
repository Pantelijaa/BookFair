using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class EventsPage : Page
    {
        private static readonly Regex _numberOnly = new(@"^\d+$");
        private EventsViewModel Vm => (EventsViewModel)DataContext;
        private readonly ITooltipHelpService _tooltipHelpService;

        // Prikaz (srpski) -> vrednost (interna, engleska) za filter statusa
        public class StatusOption
        {
            public string Display { get; set; } = string.Empty;
            public string Value { get; set; } = string.Empty;
        }

        private static readonly List<StatusOption> StatusOptions = new()
        {
            new StatusOption { Display = "Svi",      Value = "Svi" },
            new StatusOption { Display = "Priprema",  Value = "Preparation" },
            new StatusOption { Display = "Zakazan",   Value = "Scheduled" },
            new StatusOption { Display = "Otkazan",   Value = "Cancelled" },
            new StatusOption { Display = "Završen",   Value = "Finished" }
        };

        // Lista stavki u formi za kreiranje
        private ObservableCollection<string> _formItems = new();

        // --- Drag & Drop stanje ---
        private Point _dragStartPoint;
        private string? _draggedItem;
        private bool _isDragging;

        public EventsPage(long userId)
        {
            InitializeComponent();
            var eventService = App.ServiceProvider.GetRequiredService<IEventService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();
            var districtService = App.ServiceProvider.GetRequiredService<IDistrictService>();

            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
            Unloaded += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;

            // Set DataContext first
            DataContext = new EventsViewModel(eventService, citizenService, districtService, userId);

            // Setup ComboBox after DataContext
            cmbStatusFilter.ItemsSource = StatusOptions;
            cmbStatusFilter.DisplayMemberPath = "Display";
            cmbStatusFilter.SelectedValuePath = "Value";
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectionChanged += cmbStatusFilter_SelectionChanged;

            lstItems.ItemsSource = _formItems;
            SyncItemsToViewModel();

            UpdateTooltipIcons();
        }

        // ---- Tooltip pomoć: ažuriranje vidljivosti ikonica ----
        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipIcons();

        private void UpdateTooltipIcons()
        {
            var vis = _tooltipHelpService.IsEnabled ? Visibility.Visible : Visibility.Collapsed;

            // Forma za kreiranje događaja
            if (iconNewEventHelp != null) iconNewEventHelp.Visibility = vis;
            if (iconTitleHelp != null) iconTitleHelp.Visibility = vis;
            if (iconDateHelp != null) iconDateHelp.Visibility = vis;
            if (iconMinVolunteersHelp != null) iconMinVolunteersHelp.Visibility = vis;
            if (iconItemsHelp != null) iconItemsHelp.Visibility = vis;
            if (pnlItemsHelpBox != null) pnlItemsHelpBox.Visibility = vis;

            // Prijava volontera
            if (iconVolunteerItemsHelp != null) iconVolunteerItemsHelp.Visibility = vis;
        }

        // ---- Filter po statusu ----
        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStatusFilter.SelectedValue is string selectedValue)
                Vm.StatusFilter = selectedValue;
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

        // ---- Trajanje stepperi ----
        private void IncrementDurationHours_Click(object sender, RoutedEventArgs e)
            => Vm.Form.DurationHours += 1;

        private void DecrementDurationHours_Click(object sender, RoutedEventArgs e)
            => Vm.Form.DurationHours -= 1;

        private void IncrementDurationMinutes_Click(object sender, RoutedEventArgs e)
            => Vm.Form.DurationMinutes += 5;

        private void DecrementDurationMinutes_Click(object sender, RoutedEventArgs e)
            => Vm.Form.DurationMinutes -= 5;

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

        // ---- Drag & Drop: reorder stavki u listi ----

        private void lstItems_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
            _draggedItem = null;
            _isDragging = false;

            // Nađi koji ListBoxItem je kliknut
            if (e.OriginalSource is DependencyObject src)
            {
                var container = FindAncestor<ListBoxItem>(src);
                if (container != null)
                    _draggedItem = container.DataContext as string;
            }
        }

        private void lstItems_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging || _draggedItem == null) return;
            if (e.LeftButton != MouseButtonState.Pressed) return;

            var pos = e.GetPosition(null);
            var diff = _dragStartPoint - pos;

            // Pokreni drag samo ako je pomeraj dovoljno veliki (prag 5px)
            if (Math.Abs(diff.X) < 5 && Math.Abs(diff.Y) < 5) return;

            _isDragging = true;
            var data = new DataObject(typeof(string), _draggedItem);
            DragDrop.DoDragDrop(lstItems, data, DragDropEffects.Move);
            _isDragging = false;
        }

        private void lstItems_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(string)))
                e.Effects = DragDropEffects.None;
            else
                e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void lstItems_DragLeave(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }

        private void lstItems_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(string))) return;
            var droppedItem = e.Data.GetData(typeof(string)) as string;
            if (droppedItem == null || _draggedItem == null) return;

            // Nađi target element ispod kursora
            var targetItem = GetItemUnderCursor(e.GetPosition(lstItems));
            if (targetItem == null || targetItem == droppedItem) return;

            // Reorder
            var oldIndex = _formItems.IndexOf(droppedItem);
            var newIndex = _formItems.IndexOf(targetItem);
            if (oldIndex < 0 || newIndex < 0) return;

            _formItems.Move(oldIndex, newIndex);
            lstItems.SelectedItem = droppedItem;
            SyncItemsToViewModel();
            e.Handled = true;
        }

        private string? GetItemUnderCursor(Point position)
        {
            var hit = VisualTreeHelper.HitTest(lstItems, position);
            if (hit == null) return null;
            var container = FindAncestor<ListBoxItem>(hit.VisualHit);
            return container?.DataContext as string;
        }

        private static T? FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            while (current != null)
            {
                if (current is T t) return t;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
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
                MessageBox.Show(
                    "Događaj je uspešno kreiran i sada je vidljiv svim članovima kvarta.\n\nPrijavite se kao volonter da biste učestvovali!",
                    "Događaj kreiran", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(Vm.ErrorMessage, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        // ---- PDF Izveštaj (I1) ----
        private void PdfReportButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PeriodPickerDialog(Vm.DistrictName) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true) return;

            try
            {
                var fileName = $"Izvestaj_dogadjaji_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var outputPath = System.IO.Path.Combine(documentsPath, fileName);

                CommunityHub.Ui.Services.EventsPdfReportService.Generate(
                    Vm.DistrictName,
                    dialog.PeriodStart,
                    dialog.PeriodEnd,
                    Vm.AllEvents,
                    outputPath);

                var result = MessageBox.Show(
                    $"Izveštaj je sačuvan:\n{outputPath}\n\nDa li želite da ga otvorite?",
                    "Izveštaj generisan", MessageBoxButton.YesNo, MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    var psi = new System.Diagnostics.ProcessStartInfo(outputPath)
                    {
                        UseShellExecute = true
                    };
                    System.Diagnostics.Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom generisanja izveštaja: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
