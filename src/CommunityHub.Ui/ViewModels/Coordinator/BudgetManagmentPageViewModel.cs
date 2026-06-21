using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class BudgetManagementPageViewModel : ViewModelBase
    {
        private readonly IBudgetCategoryService _budgetCategoryService;
        private readonly IDonationService _donationService;
        private readonly BudgetPdfReportService _budgetPdfReportService;

        private Dictionary<RegisterDistrictDto, List<BudgetCategoryDto>> _districtData;
        private ObservableCollection<DonationDto> _donations;
        private ObservableCollection<DistrictExpenseDto> _expenses;

        public ObservableCollection<RegisterDistrictDto> Districts { get; } = new();

        public ObservableCollection<BudgetCategoryDto> Categories { get; } = new();

        public ObservableCollection<DonationDto> Donations
        {
            get => _donations;
            set
            {
                _donations = value;
                OnPropertyChanged();
            }
        } 
        public ObservableCollection<DistrictExpenseDto> Expenses
        {
            get => _expenses;
            set
            {
                _expenses = value;
                OnPropertyChanged();
            }
        }

        private RegisterDistrictDto _selectedDistrict;
        public RegisterDistrictDto SelectedDistrict
        {
            get => _selectedDistrict;
            set
            {
                _selectedDistrict = value;
                OnPropertyChanged();

                LoadCategoriesForDistrict();
            }
        }

        private BudgetCategoryDto _selectedCategory;
        public BudgetCategoryDto SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                LoadExpensesForCategory();
                LoadDonationsForCategory();
            }
        }

        public decimal TotalCollected =>
            Categories.Sum(x => x.AmountCollected);

        public decimal TotalSpent =>
            Categories.Sum(x => x.AmountSpent);

        public decimal FreeFunds =>
            TotalCollected - TotalSpent;

        public int CategoryCount =>
            Categories.Count;
        public ICommand AddExpenseCommand { get; }
        public ICommand GenerateReportCommand { get; }  
        public BudgetManagementPageViewModel(
            IBudgetCategoryService budgetCategoryService,
            IDonationService donationService,
            long coordinatorId)
        {
            _budgetCategoryService = budgetCategoryService;
            _donationService = donationService;
            _budgetPdfReportService = new BudgetPdfReportService(budgetCategoryService, donationService);

            LoadData(coordinatorId);
            AddExpenseCommand = new RelayCommand(
                execute: _ => AddExpense(),
                canExecute: _ => SelectedCategory != null
            );
            GenerateReportCommand = new RelayCommand(
                execute: _ => GenerateReport(),
                canExecute: _ => SelectedDistrict != null
            );

        }
        public void GenerateReport()
        {
            try

            {

                var fileName = $"Izvestaj_budzet_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                var outputPath = Path.Combine(

                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),

                    fileName);



                _budgetPdfReportService.Generate(

                    SelectedDistrict.Name,

                    SelectedDistrict.Id,

                    outputPath);



                var result = MessageBox.Show(

                    $"Izveštaj je sačuvan:\n{outputPath}\n\nDa li želite da ga otvorite?",

                    "Izveštaj generisan",

                    MessageBoxButton.YesNo,

                    MessageBoxImage.Information);



                if (result == MessageBoxResult.Yes)

                {

                    Process.Start(new ProcessStartInfo(outputPath)

                    {

                        UseShellExecute = true

                    });

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show(

                    $"Greška prilikom generisanja izveštaja: {ex.Message}",

                    "Greška",

                    MessageBoxButton.OK,

                    MessageBoxImage.Error);

            }



        }

        public void AddExpense()
        {
            if (SelectedCategory == null)
                return;
            NewExpensesDialog NewExpensesDialog = new NewExpensesDialog(_donationService, SelectedCategory);
            NewExpensesDialog.ShowDialog();
            LoadExpensesForCategory();

        }

        private void LoadData(long coordinatorId)
        {
            _districtData =
                _budgetCategoryService.GetAllForCoordinator(coordinatorId);

            Districts.Clear();

            foreach (var district in _districtData.Keys)
            {
                Districts.Add(district);
            }

            SelectedDistrict = Districts.FirstOrDefault();
        }
        private void LoadDonationsForCategory()
        {
            if (SelectedCategory == null)
                return;
            Donations = new ObservableCollection<DonationDto>(
                _donationService.GetDonationsForCategory(SelectedCategory.Id));
        }
        private void LoadExpensesForCategory()
        {
            if (SelectedCategory == null)
                return;
            Expenses = new ObservableCollection<DistrictExpenseDto>(
                _donationService.GetExpensesForCategory(SelectedCategory.Id));
        }

        private void LoadCategoriesForDistrict()
        {
            Categories.Clear();

            if (SelectedDistrict == null)
                return;

            foreach (var category in _districtData[SelectedDistrict])
            {
                Categories.Add(category);
            }

            OnPropertyChanged(nameof(TotalCollected));
            OnPropertyChanged(nameof(TotalSpent));
            OnPropertyChanged(nameof(FreeFunds));
            OnPropertyChanged(nameof(CategoryCount));
        }
    }
}
