using System;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for ServicePage.xaml
    /// </summary>
    public partial class ServicePage : Page
    {
        public ServicePage(long userId)
        {
            InitializeComponent();
            var serviceService = ServiceProviderServiceExtensions.GetRequiredService<IServiceService>(App.ServiceProvider);
            var serviceAppointmentService = ServiceProviderServiceExtensions.GetRequiredService<IServiceAppointmentService>(App.ServiceProvider);
            var reviewService = ServiceProviderServiceExtensions.GetRequiredService<IServiceReviewService>(App.ServiceProvider);
            this.DataContext = new ServicePageViewModel(serviceService, serviceAppointmentService, reviewService, userId);
        }

    }
}
