using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class BudgetManagmentPage : Page, IDemoPage
    {
        public BudgetManagmentPage(long userId)
        {
            InitializeComponent();
            var budgetCategoryService = App.ServiceProvider.GetRequiredService<IBudgetCategoryService>();
            var donationService = App.ServiceProvider.GetRequiredService<IDonationService>();
            var viewModel = new ViewModels.Coordinator.BudgetManagementPageViewModel(budgetCategoryService, donationService, userId);
            DataContext = viewModel;
        }

        public async Task StartSimulationAsync(CancellationToken ct)
        {
            // Step 1: Automatically select the first District
            await Task.Delay(600, ct);
            Dispatcher.Invoke(() => {
                if (DistrictComboBox != null && DistrictComboBox.Items.Count > 0)
                {
                    DistrictComboBox.SelectedIndex = 0;
                }
            });

            // Step 2: Select the first Budget Category
            await Task.Delay(1000, ct);
            Dispatcher.Invoke(() => {
                var selector = CategorySelectorControl as System.Windows.Controls.Primitives.Selector;
                if (selector != null && selector.Items.Count > 0)
                {
                    selector.SelectedIndex = 0;
                }
            });

            // Step 3: Switch to the Expenses tab ("Troškovi")
            await Task.Delay(1000, ct);
            Dispatcher.Invoke(() => {
                if (BudgetTabControl != null && BudgetTabControl.Items.Count > 1)
                {
                    BudgetTabControl.SelectedIndex = 1;
                }
            });

            // Step 4: Click the "Dodaj trošak" button to open the dialog
            await Task.Delay(1000, ct);
            Dispatcher.Invoke(() => {
                if (DataContext is ViewModels.Coordinator.BudgetManagementPageViewModel vm)
                {
                    if (vm.AddExpenseCommand != null && vm.AddExpenseCommand.CanExecute(null))
                    {
                        vm.AddExpenseCommand.Execute(null);
                    }
                }
            });

            // Step 5: Wait for the automated dialog to finish and switch back to Donations ("Prihodi")
            await Task.Delay(4000, ct);
            Dispatcher.Invoke(() => {
                if (BudgetTabControl != null && BudgetTabControl.Items.Count > 0)
                {
                    BudgetTabControl.SelectedIndex = 0;
                }
            });
        }

    }
}
