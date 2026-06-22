using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class CoordinatorReviewViewModel : ViewModelBase
    {
        private readonly ICoordinatorReviewService _reviewService;
        private readonly ICitizenService _citizenService;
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

        // --- Selektovana recenzija ---
        private CoordinatorReviewDto? _selectedReview;
        public CoordinatorReviewDto? SelectedReview
        {
            get => _selectedReview;
            set => SetProperty(ref _selectedReview, value);
        }

        // --- Nova recenzija ---
        private int _newRating = 0;
        public int NewRating
        {
            get => _newRating;
            set => SetProperty(ref _newRating, value);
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

        // --- Computed ---
        public bool IsExplanationRequired => NewRating > 0 && NewRating < 3;

        public System.Collections.Generic.List<int> AvailableRatings => new() { 1, 2, 3, 4, 5 };

        // --- Commands ---
        public ICommand SubmitReviewCommand { get; }
        public ICommand ReportReviewCommand { get; }
        public ICommand RefreshCommand { get; }

        public CoordinatorReviewViewModel(
            ICoordinatorReviewService reviewService,
            ICitizenService citizenService,
            long userId)
        {
            _reviewService = reviewService;
            _citizenService = citizenService;
            _userId = userId;

            SubmitReviewCommand = new RelayCommand(_ => ExecuteSubmitReview());
            ReportReviewCommand = new RelayCommand(p => ExecuteReportReview(p));
            RefreshCommand = new RelayCommand(_ => LoadReviews());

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

            // Validacija: ocena mora biti odabrana
            if (NewRating == 0)
            {
                ErrorMessage = "Molimo odaberite ocenu (1–5) pre objavljivanja recenzije.";
                SuccessMessage = string.Empty;
                return;
            }

            // Validacija: obrazloženje obavezno za ocene ispod 3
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
                NewRating = 0;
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

            // Uvijek resetuj poruke prije akcije da korisnik vidi svježi status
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

        public string GetRatingStars(int rating) => new string('★', rating) + new string('☆', 5 - rating);
    }
}