using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for RequestManagmentPage.xaml
    /// </summary>
    public partial class RequestManagmentPage : Page
    {
        public RequestManagmentPage(long coordinatorId)
        {
            InitializeComponent();
            var requestService = App.ServiceProvider.GetRequiredService<IDistrictAccessRequestService>();
            this.DataContext = new RequestManagmentViewModel(requestService, coordinatorId);
            
            InitializeFilters();
            LoadRequests();
        }

        private void InitializeFilters()
        {
            if (StatusFilterComboBox.Items.Count == 0)
            {
                StatusFilterComboBox.Items.Add(new ComboBoxItem { Content = "All" });
                StatusFilterComboBox.Items.Add(new ComboBoxItem { Content = "Pending" });
                StatusFilterComboBox.Items.Add(new ComboBoxItem { Content = "Approved" });
                StatusFilterComboBox.Items.Add(new ComboBoxItem { Content = "Rejected" });
                StatusFilterComboBox.SelectedIndex = 0;
            }

            if (SortOrderComboBox.Items.Count == 0)
            {
                SortOrderComboBox.Items.Add(new ComboBoxItem { Content = "Newest First" });
                SortOrderComboBox.Items.Add(new ComboBoxItem { Content = "Oldest First" });
                SortOrderComboBox.SelectedIndex = 0;
            }
        }

        private void LoadRequests()
        {
            if (this.DataContext is not RequestManagmentViewModel viewModel)
                return;

            var selectedStatus = (StatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            var selectedSort = (SortOrderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var status = selectedStatus == "All" ? null : selectedStatus;
            var sortOrder = selectedSort == "Oldest First" ? "asc" : "desc";

            viewModel.LoadRequests(status, sortOrder);
        }

        private void ApplyFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem is not DistrictAccessRequestDto selectedRequest)
                return;

            if (selectedRequest.Status != "Pending")
            {
                MessageBox.Show("Only pending requests can be approved.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (this.DataContext is RequestManagmentViewModel viewModel)
            {
                try
                {
                    viewModel.Approve(selectedRequest.Id);
                    LoadRequests();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem is not DistrictAccessRequestDto selectedRequest)
                return;

            if (selectedRequest.Status == "Approved")
            {
                MessageBox.Show("Once approved a request can't be rejected.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var reasonDialog = new RejectionReasonDialog();
            if (reasonDialog.ShowDialog() == true)
            {
                var reason = reasonDialog.RejectionReason;
                if (this.DataContext is RequestManagmentViewModel viewModel)
                {
                    try
                    {
                        viewModel.Reject(selectedRequest.Id, reason);
                        LoadRequests();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
