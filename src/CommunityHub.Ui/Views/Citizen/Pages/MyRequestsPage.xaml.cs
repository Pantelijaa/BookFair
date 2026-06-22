using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MyRequestsPage : Page
    {
        private readonly MyRequestsViewModel _vm;

        public MyRequestsPage(
            IDistrictAccessRequestService requestService,
            ICitizenService citizenService,
            long userId)
        {
            InitializeComponent();

            _vm = new MyRequestsViewModel(requestService, citizenService, userId);

            // VM mijenja Requests kolekciju -> osvezi DataGrid
            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_vm.Requests))
                    dgRequests.ItemsSource = _vm.Requests;
                else if (e.PropertyName == nameof(_vm.ErrorMessage))
                    ShowError(_vm.ErrorMessage);
                else if (e.PropertyName == nameof(_vm.InfoMessage))
                    ShowSuccess(_vm.InfoMessage);
            };

            // Pocetno punjenje
            dgRequests.ItemsSource = _vm.Requests;

            // Prikaži eventualne inicijalne poruke
            if (!string.IsNullOrWhiteSpace(_vm.ErrorMessage)) ShowError(_vm.ErrorMessage);
            if (!string.IsNullOrWhiteSpace(_vm.InfoMessage)) ShowSuccess(_vm.InfoMessage);
        }

        // ── Inline prikaz poruka ──────────────────────────────────────────────

        private void ShowError(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                pnlError.Visibility = Visibility.Collapsed;
                return;
            }
            txtError.Text = message;
            pnlError.Visibility = Visibility.Visible;
            pnlSuccess.Visibility = Visibility.Collapsed;
        }

        private void ShowSuccess(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                pnlSuccess.Visibility = Visibility.Collapsed;
                return;
            }
            txtSuccess.Text = message;
            pnlSuccess.Visibility = Visibility.Visible;
            pnlError.Visibility = Visibility.Collapsed;
        }

        // ── Filter / sort ────────────────────────────────────────────────────

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null) return;
            if (cmbStatusFilter.SelectedItem is ComboBoxItem item)
                _vm.StatusFilter = item.Tag?.ToString() ?? "Svi statusi";
        }

        private void cmbDateSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null) return;
            if (cmbDateSort.SelectedItem is ComboBoxItem item)
                _vm.SortDescending = item.Content?.ToString() == "Najnoviji prvi";
        }

        // ── Selection ────────────────────────────────────────────────────────

        private void dgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null) return;
            _vm.SelectedRequest = dgRequests.SelectedItem as DistrictAccessRequestDto;
            btnDelete.IsEnabled = _vm.CanDelete;
        }

        // ── Commands ─────────────────────────────────────────────────────────

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _vm.LoadRequests();
            dgRequests.ItemsSource = _vm.Requests;
            ShowSuccess("Lista zahteva je osvežena.");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedRequest == null) return;

            var confirm = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete zahtev za kvart '{_vm.SelectedRequest.DistrictName}'?",
                "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            _vm.DeleteCommand.Execute(null);

            // Poruke se prikazuju inline (kroz PropertyChanged handler)
            dgRequests.ItemsSource = _vm.Requests;
            btnDelete.IsEnabled = _vm.CanDelete;
        }
    }
}