using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class ReviewPageViewModel : ViewModelBase
    {
        private readonly long _coordinatorId;
        private readonly ICoordinatorReviewService _reviewService;
        
        private double _averageRating;
        private ObservableCollection<AnonymousReveiwDto> _reviews;

        public double AverageRating
        {
            get => _averageRating;
            set => SetProperty(ref _averageRating, value);
        }
        public ObservableCollection<AnonymousReveiwDto> Reviews
        {
            get => _reviews;
            set => SetProperty(ref _reviews, value);
        }
        public ReviewPageViewModel(long coordinatorId, ICoordinatorReviewService reviewService)
        {
            _coordinatorId = coordinatorId;
            _reviewService = reviewService;
            LoadReviews();
        }
        public void LoadReviews()
        {
            var reviews = _reviewService.GetReviewsForCoordinator(_coordinatorId);
            Reviews = new ObservableCollection<AnonymousReveiwDto>(reviews);
            AverageRating = _reviewService.GetAverageRatingForCoordinator(_coordinatorId);
        }
        
    }
}
