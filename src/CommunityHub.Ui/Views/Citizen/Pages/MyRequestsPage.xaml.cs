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
            };

            // Pocetno punjenje
            dgRequests.ItemsSource = _vm.Requests;
        }

        // ── Filter / sort ────────────────────────────────────────────────────

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null) return;
            if (cmbStatusFilter.SelectedItem is ComboBoxItem item)
                _vm.StatusFilter = item.Content?.ToString() ?? "Svi statusi";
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
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedRequest == null) return;

            var confirm = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete zahtev za kvart '{_vm.SelectedRequest.DistrictName}'?",
                "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            _vm.DeleteCommand.Execute(null);

            if (!string.IsNullOrWhiteSpace(_vm.ErrorMessage))
                MessageBox.Show(_vm.ErrorMessage, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            else if (!string.IsNullOrWhiteSpace(_vm.InfoMessage))
                MessageBox.Show(_vm.InfoMessage, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
