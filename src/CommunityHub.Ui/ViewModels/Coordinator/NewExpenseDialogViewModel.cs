using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class NewExpenseDialogViewModel : ViewModelBase
    {
        private readonly IDonationService _donationService;
        private readonly BudgetCategoryDto _budgetCategory;

        private string _description;
        private string _amount;

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Amount
        {
            get => _amount;
            set
            {
                if (_amount != value)
                {
                    _amount = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsValid));
                }
            }
        }
        
        public BudgetCategoryDto BudgetCategory
        {
            get => _budgetCategory;

        }
        public bool IsValid => decimal.TryParse(Amount, out decimal result) && result > 0;
        public ICommand AddExpenseCommand { get; }
        public NewExpenseDialogViewModel(IDonationService donationService, BudgetCategoryDto budgetCategory)
        {
            _donationService = donationService;
            _budgetCategory = budgetCategory;
            AddExpenseCommand = new RelayCommand(
                execute: _ => AddExpense()
            );
        }
        public void AddExpense()
        {
            var expenseDto = new DistrictExpenseDto
            {
                Amount = Decimal.Parse(Amount),
                CategoryId = BudgetCategory.Id,
                CategoryName = BudgetCategory.Name,
                DistrictId = BudgetCategory.DistrictId,
                Description = Description
            };
            if (!_donationService.AddExpense(expenseDto))
            {
                MessageBox.Show("Nema dovoljno sredstava.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}
