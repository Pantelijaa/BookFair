using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Mappers;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class DonationViewModel : ViewModelBase
    {
        private readonly IDonationService _donationService;
        private readonly ICitizenService _citizenService;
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

        private DonationCategoryItem _selectedCategoryItem;
        public DonationCategoryItem SelectedCategoryItem
        {
            get => _selectedCategoryItem;
            set => SetProperty(ref _selectedCategoryItem, value);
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

        // --- Computed ---
        public List<DonationCategoryItem> AvailableCategories { get; } = new()
        {
            new(DonationCategory.StreetArrangement, "Uređenje ulica"),
            new(DonationCategory.ParkArrangement,   "Uređenje parkova"),
            new(DonationCategory.Lighting,           "Rasveta"),
            new(DonationCategory.Cleanliness,        "Čistoća"),
            new(DonationCategory.Greenery,           "Zelenilo"),
            new(DonationCategory.EmergencyRepairs,   "Hitne popravke"),
            new(DonationCategory.Other,              "Ostalo"),
        };

        // --- Commands ---
        public ICommand DonateCommand { get; }
        public ICommand RefreshCommand { get; }

        public DonationViewModel(
            IDonationService donationService,
            ICitizenService citizenService,
            long userId)
        {
            _donationService = donationService;
            _citizenService = citizenService;
            _userId = userId;

            _selectedCategoryItem = AvailableCategories[0];

            DonateCommand = new RelayCommand(_ => ExecuteDonate());
            RefreshCommand = new RelayCommand(_ => LoadData());

            InitializeCitizen();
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
                Budget = _donationService.GetBudget(_districtId);
                var expenses = _donationService.GetExpenseHistory(_districtId);
                Expenses = new ObservableCollection<DistrictExpenseDto>(expenses);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ExecuteDonate()
        {
            try
            {
                var dto = new CreateDonationDto
                {
                    CitizenId = _citizenId,
                    DistrictId = _districtId,
                    Amount = DonationAmount,
                    Category = SelectedCategoryItem?.Value ?? DonationCategory.Other
                };

                _donationService.Donate(dto);

                var categoryDisplay = SelectedCategoryItem?.Display ?? "Ostalo";
                LastDonationInfo = $"Poslednja donacija: {DonationAmount:N2} RSD — {categoryDisplay} — {DateTime.Now:d.M.yyyy. HH:mm}";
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
    }

    public class DonationCategoryItem
    {
        public DonationCategory Value { get; }
        public string Display { get; }
        public DonationCategoryItem(DonationCategory value, string display)
        {
            Value = value;
            Display = display;
        }
    }
}