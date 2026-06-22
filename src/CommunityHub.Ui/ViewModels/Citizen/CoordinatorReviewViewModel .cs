using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class CoordinatorReviewViewModel : ViewModelBase, IDisposable
    {
        private readonly ICoordinatorReviewService _reviewService;
        private readonly ICitizenService _citizenService;
        private readonly ITooltipHelpService _tooltipHelpService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Lista recenzija ---
        private ObservableCollection<CoordinatorReviewDto> _reviews = new();
        public ObservableCollection<CoordinatorReviewDto> Reviews
        {
            get => _reviews;
            set => SetProperty(ref _reviews, value);
        }

        // --- Nova recenzija ---
        private int _newRating = 0;
        public int NewRating
        {
            get => _newRating;
            set
            {
                if (SetProperty(ref _newRating, value))
                {
                    OnPropertyChanged(nameof(IsExplanationRequired));
                    // Automatski osvežavamo stanja za sve RadioButton bindinge u XAML-u
                    OnPropertyChanged(nameof(IsRating1Checked));
                    OnPropertyChanged(nameof(IsRating2Checked));
                    OnPropertyChanged(nameof(IsRating3Checked));
                    OnPropertyChanged(nameof(IsRating4Checked));
                    OnPropertyChanged(nameof(IsRating5Checked));
                }
            }
        }

        private string _newExplanation = string.Empty;
        public string NewExplanation
        {
            get => _newExplanation;
            set => SetProperty(ref _newExplanation, value);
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

        // --- Tooltip Vidljivost ---
        public bool IsTooltipEnabled => _tooltipHelpService.IsEnabled;

        // --- RadioButton Helper Properties (MVVM zamena za IsChecked) ---
        public bool IsRating1Checked { get => NewRating == 1; set { if (value) NewRating = 1; } }
        public bool IsRating2Checked { get => NewRating == 2; set { if (value) NewRating = 2; } }
        public bool IsRating3Checked { get => NewRating == 3; set { if (value) NewRating = 3; } }
        public bool IsRating4Checked { get => NewRating == 4; set { if (value) NewRating = 4; } }
        public bool IsRating5Checked { get => NewRating == 5; set { if (value) NewRating = 5; } }

        public bool IsExplanationRequired => NewRating > 0 && NewRating < 3;

        // --- Commands ---
        public ICommand SubmitReviewCommand { get; }
        public ICommand ReportReviewCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SelectRatingCommand { get; }

        public CoordinatorReviewViewModel(
            ICoordinatorReviewService reviewService,
            ICitizenService citizenService,
            ITooltipHelpService tooltipHelpService,
            long userId)
        {
            _reviewService = reviewService;
            _citizenService = citizenService;
            _tooltipHelpService = tooltipHelpService;
            _userId = userId;

            SubmitReviewCommand = new RelayCommand(_ => ExecuteSubmitReview());
            ReportReviewCommand = new RelayCommand(p => ExecuteReportReview(p));
            RefreshCommand = new RelayCommand(_ => LoadReviews());
            SelectRatingCommand = new RelayCommand(p => { if (p != null) NewRating = Convert.ToInt32(p); });

            // Pretplata na promenu tooltip servisa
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
                LoadReviews();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public void LoadReviews()
        {
            if (_districtId == 0) return;
            try
            {
                var reviews = _reviewService.GetReviewsByDistrict(_districtId);
                Reviews = new ObservableCollection<CoordinatorReviewDto>(reviews);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ExecuteSubmitReview()
        {
            if (_districtId == 0)
            {
                ErrorMessage = "Niste član nijednog kvarta. Ne možete ostaviti recenziju.";
                return;
            }

            if (NewRating == 0)
            {
                ErrorMessage = "Molimo odaberite ocenu (1–5) pre objavljivanja recenzije.";
                SuccessMessage = string.Empty;
                return;
            }

            if (NewRating < 3 && string.IsNullOrWhiteSpace(NewExplanation))
            {
                ErrorMessage = "Za ocenu ispod 3 morate navesti obrazloženje.";
                SuccessMessage = string.Empty;
                return;
            }

            try
            {
                var dto = new CreateCoordinatorReviewDto
                {
                    CitizenId = _citizenId,
                    DistrictId = _districtId,
                    Rating = NewRating,
                    Explanation = string.IsNullOrWhiteSpace(NewExplanation) ? null : NewExplanation
                };

                _reviewService.AddReview(dto);

                SuccessMessage = "Recenzija je uspešno dodata!";
                ErrorMessage = string.Empty;
                NewRating = 0; // Ovo okida reset svih IsRatingXChecked svojstava i prazni RadioButtons na UI!
                NewExplanation = string.Empty;
                LoadReviews();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                SuccessMessage = string.Empty;
            }
        }

        private void ExecuteReportReview(object? parameter)
        {
            if (parameter is not long reviewId) return;
            if (_districtId == 0) return;

            SuccessMessage = string.Empty;
            ErrorMessage = string.Empty;

            try
            {
                bool removed = _reviewService.ReportReview(reviewId, _citizenId);
                SuccessMessage = removed
                    ? "Recenzija je uklonjena zbog prevelikog broja prijava."
                    : "Recenzija je uspešno prijavljena.";
                LoadReviews();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public void Dispose()
        {
            _tooltipHelpService.Changed -= OnTooltipHelpChanged;
        }
    }
}