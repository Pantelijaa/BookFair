using CommunityHub.Application.API.Public;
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
    /// Interaction logic for BudgetManagmentPage.xaml
    /// </summary>
    public partial class BudgetManagmentPage : Page
    {
        public BudgetManagmentPage(long userId)
        {
            InitializeComponent();
            var budgetCategoryService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();
            var donationService = App.ServiceProvider.GetRequiredService<IDonationService>();
            var viewModel = new ViewModels.Coordinator.BudgetManagementPageViewModel(budgetCategoryService, donationService, userId);
            DataContext = viewModel;
        }

    }
}
