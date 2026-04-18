using System.Windows;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for RejectionReasonDialog.xaml
    /// </summary>
    public partial class RejectionReasonDialog : Window
    {
        public string RejectionReason { get; private set; }

        public RejectionReasonDialog()
        {
            InitializeComponent();
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            RejectionReason = RejectionReasonTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}