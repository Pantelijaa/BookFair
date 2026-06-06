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
    /// Interaction logic for ReviewServicerDialog.xaml
    /// </summary>
    public partial class ReviewServicerDialog : Window
    {
        public ReviewServicerDialog(IServiceReviewService serviceReviewService, IServiceAppointmentService serviceAppointmentService, long serviceAppointmentId)
        {
            InitializeComponent();
            this.DataContext = new ReviewServicerDialogViewModel(serviceReviewService, serviceAppointmentService, serviceAppointmentId);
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
