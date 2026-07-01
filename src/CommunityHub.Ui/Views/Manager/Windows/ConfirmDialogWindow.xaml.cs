using System.Windows;

namespace CommunityHub.Ui.Views.Manager.Windows
{
    public partial class ConfirmDialogWindow : Window
    {
        public ConfirmDialogWindow(string message, string title)
        {
            InitializeComponent();

            MessageTextBlock.Text = message;
            TitleTextBlock.Text = title;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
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
