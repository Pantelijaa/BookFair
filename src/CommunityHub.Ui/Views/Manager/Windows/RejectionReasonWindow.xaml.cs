using System.Windows;

namespace CommunityHub.Ui.Views.Manager.Windows
{
    public partial class RejectionReasonWindow : Window
    {
        public string RejectionReason { get; private set; } = string.Empty;

        public RejectionReasonWindow(string residentName)
        {
            InitializeComponent();
            Title = $"Reject Access for {residentName}";
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReasonTextBox.Text))
            {
                MessageBox.Show("Please enter a rejection reason.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RejectionReason = ReasonTextBox.Text.Trim();
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
