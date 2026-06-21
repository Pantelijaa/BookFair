using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage(long userId, Action navigateToRequestsAction, Action navigateToStatisticsAction, Action navigateToBudgetAction)
        {
            InitializeComponent();
            var requestService = App.ServiceProvider.GetRequiredService<IDistrictAccessRequestService>();
            var budgetCategoryService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();
            var budgetService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();
            var serviceAppointmentService = App.ServiceProvider.GetRequiredService<IServiceAppointmentService>();
            var reviewService = App.ServiceProvider.GetRequiredService<ICoordinatorReviewService>();
            var reservationService = App.ServiceProvider.GetRequiredService<ICityObjectReservationService>();
            DataContext = new HomePageViewModel(userId, requestService, budgetCategoryService, serviceAppointmentService, reviewService, reservationService, navigateToRequestsAction, navigateToStatisticsAction, navigateToBudgetAction);
        }
    }
}
