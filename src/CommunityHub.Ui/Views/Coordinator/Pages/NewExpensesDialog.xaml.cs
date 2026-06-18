using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    public partial class NewExpensesDialog : Window
    {
        public NewExpensesDialog(IDonationService donationService, BudgetCategoryDto category)
        {
            InitializeComponent();
            var viewModel = new NewExpenseDialogViewModel(donationService, category);
            DataContext = viewModel;

            // NEW: Automatically run script actions if Demo mode is active
            if (HomeWindow.IsDemoActive)
            {
                this.Loaded += async (s, e) => await RunExpenseDemoSimulationAsync(viewModel);
            }
        }

        private async Task RunExpenseDemoSimulationAsync(NewExpenseDialogViewModel vm)
        {
            try
            {
                // 1. Give the modal a brief moment to draw itself on screen
                await Task.Delay(800);

                // 2. Simulate typing a description and amount into the ViewModel properties
                vm.Description = "Automatska nabavka sadnica za uređenje zelenila u kvartu";
                vm.Amount = "10";

                // 3. Pause briefly so the evaluator can read what was input
                await Task.Delay(1200);

                // 4. Fire the command programmatically
                if (vm.AddExpenseCommand != null && vm.AddExpenseCommand.CanExecute(null))
                {
                    vm.AddExpenseCommand.Execute(null);
                }

                // 5. Dismiss the window cleanly
                this.Close();
            }
            catch (Exception)
            {
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}