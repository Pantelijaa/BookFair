using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Coordinator
{
    public partial class ScheduleServiceDialog : Window
    {
        public int? DurationHours { get; private set; }

        public ScheduleServiceDialog()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(HoursTextBox.Text, out int hours) && hours > 0 && hours <= 12)
            {
                DurationHours = hours;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Molim unesi validan broj sati (veći od 0 i manji ili jednak 12).", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
