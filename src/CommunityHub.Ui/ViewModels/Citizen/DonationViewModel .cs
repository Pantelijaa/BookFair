using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows; // Potrebno za MessageBox
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class DonationViewModel : ViewModelBase, IDisposable
    {
        private readonly IDonationService _donationService;
        private readonly ICitizenService _citizenService;
        private readonly IBudgetCategoryService _budgetCategoryService;
        private readonly ITooltipHelpService _tooltipHelpService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Budžet ---
        private DistrictBudgetDto? _budget;
        public DistrictBudgetDto? Budget
        {
            get => _budget;
            set => SetProperty(ref _budget, value);
        }

        // --- Istorija troškova ---
        private ObservableCollection<DistrictExpenseDto> _expenses = new();
        public ObservableCollection<DistrictExpenseDto> Expenses
        {
            get => _expenses;
            set => SetProperty(ref _expenses, value);
        }

        // --- Nova donacija ---
        private decimal _donationAmount;
        public decimal DonationAmount
        {
            get => _donationAmount;
            set => SetProperty(ref _donationAmount, value);
        }

        // Kategorije se učitavaju iz baze
        public ObservableCollection<BudgetCategoryDto> AvailableCategories { get; } = new();

        private BudgetCategoryDto? _selectedCategory;
        public BudgetCategoryDto? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        // --- Poruke ---
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        private string _lastDonationInfo = string.Empty;
        public string LastDonationInfo
        {
            get => _lastDonationInfo;
            set => SetProperty(ref _lastDonationInfo, value);
        }

        // --- Tooltip Vidljivost ---
        public bool IsTooltipEnabled => _tooltipHelpService.IsEnabled;

        // --- Funkcija za potvrdu (Omogućava lakše pisanje Unit Testova) ---
        public Func<string, string, bool> ConfirmAction { get; set; } = (message, title) =>
        {
            var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        };

        // --- Commands ---
        public ICommand DonateCommand { get; }
        public ICommand RefreshCommand { get; }

        public DonationViewModel(
            IDonationService donationService,
            ICitizenService citizenService,
            IBudgetCategoryService budgetCategoryService,
            ITooltipHelpService tooltipHelpService,
            long userId)
        {
            _donationService = donationService;
            _citizenService = citizenService;
            _budgetCategoryService = budgetCategoryService;
            _tooltipHelpService = tooltipHelpService;
            _userId = userId;

            DonateCommand = new RelayCommand(_ => ExecuteDonate());
            RefreshCommand = new RelayCommand(_ => LoadData());

            _tooltipHelpService.Changed += OnTooltipHelpChanged;

            InitializeCitizen();
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(IsTooltipEnabled));
        }

        private void InitializeCitizen()
        {
            try
            {
                var citizen = _citizenService.GetByUserId(_userId);
                if (citizen == null)
                {
                    ErrorMessage = "Nije moguće učitati podatke o građaninu.";
                    return;
                }
                _citizenId = citizen.Id;
                _districtId = citizen.CurrentDistrictId ?? 0;
                if (_districtId == 0)
                {
                    ErrorMessage = "Niste član nijednog kvarta.";
                    return;
                }
                LoadData();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public void LoadData()
        {
            if (_districtId == 0) return;
            try
            {
                var categories = _budgetCategoryService.GetCategoriesForDistrict(_districtId);
                AvailableCategories.Clear();
                foreach (var cat in categories)
                    AvailableCategories.Add(cat);

                if (AvailableCategories.Count > 0 && _selectedCategory == null)
                    SelectedCategory = AvailableCategories[0];

                Budget = _donationService.GetBudget(_districtId);
                var expenses = _donationService.GetExpenseHistory(_districtId);
                Expenses = new ObservableCollection<DistrictExpenseDto>(expenses);

                var lastDonation = _donationService.GetLastDonationForCitizen(_citizenId, _districtId);
                LastDonationInfo = lastDonation != null
                    ? $"Poslednja donacija: {lastDonation.Amount:N2} RSD — {lastDonation.CategoryName} — {lastDonation.DonatedAt:d.M.yyyy. HH:mm}"
                    : string.Empty;

                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ExecuteDonate()
        {
            // 1. Validacija podataka
            if (SelectedCategory == null)
            {
                ErrorMessage = "Odaberite kategoriju donacije.";
                SuccessMessage = string.Empty;
                return;
            }

            if (DonationAmount <= 0)
            {
                ErrorMessage = "Iznos donacije mora biti veći od 0 RSD.";
                SuccessMessage = string.Empty;
                return;
            }

            // 2. Potvrda preko akcije (koja poziva MessageBox na UI nivou)
            string msg = $"Da li ste sigurni da želite da uplatite {DonationAmount:N2} RSD za kategoriju \"{SelectedCategory.Name}\"?\n\nOva akcija se ne može poništiti.";
            bool isConfirmed = ConfirmAction.Invoke(msg, "Potvrda donacije");

            if (!isConfirmed) return;

            // 3. Izvršavanje donacije
            try
            {
                var dto = new CreateDonationDto
                {
                    CitizenId = _citizenId,
                    DistrictId = _districtId,
                    Amount = DonationAmount,
                    CategoryId = SelectedCategory.Id
                };

                _donationService.Donate(dto);

                LastDonationInfo = $"Poslednja donacija: {DonationAmount:N2} RSD — {SelectedCategory.Name} — {DateTime.Now:d.M.yyyy. HH:mm}";
                SuccessMessage = "Donacija je uspešno evidentirana!";
                ErrorMessage = string.Empty;
                DonationAmount = 0;
                LoadData();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        public void Dispose()
        {
            _tooltipHelpService.Changed -= OnTooltipHelpChanged;
        }
    }
}