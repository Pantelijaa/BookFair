using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for ReReviewServiceDialog.xaml
    /// </summary>
    public partial class ReReviewServiceDialog : Window
    {
        public ReReviewServiceDialog(IServiceReviewService reviewService, IServiceAppointmentService serviceAppointmentService, long serviceAppointmentId, long serviceReviewId)
        {
            InitializeComponent();
            var ViewModel = new ReReviewServiceDialogViewModel(reviewService, serviceAppointmentService, serviceAppointmentId, serviceReviewId);
            DataContext = ViewModel;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
