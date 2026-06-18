using System;
using System.Windows;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class PeriodPickerDialog : Window
    {
        public DateTime PeriodStart { get; private set; }
        public DateTime PeriodEnd { get; private set; }

        public PeriodPickerDialog(string districtName)
        {
            InitializeComponent();
            dpFrom.SelectedDate = DateTime.Today.AddMonths(-1);
            dpTo.SelectedDate = DateTime.Today;
            txtDistrictName.Text = string.IsNullOrWhiteSpace(districtName)
                ? "—"
                : districtName;
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (dpFrom.SelectedDate == null || dpTo.SelectedDate == null)
            {
                txtError.Text = "Molimo izaberite oba datuma.";
                return;
            }

            if (dpFrom.SelectedDate.Value > dpTo.SelectedDate.Value)
            {
                txtError.Text = "Početni datum mora biti pre krajnjeg datuma.";
                return;
            }

            PeriodStart = dpFrom.SelectedDate.Value;
            PeriodEnd = dpTo.SelectedDate.Value;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
