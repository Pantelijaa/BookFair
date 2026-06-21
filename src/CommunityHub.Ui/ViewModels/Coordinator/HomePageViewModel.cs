using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class HomePageViewModel : ViewModelBase
    {
        private readonly long _coordinatorId;
        private readonly IDistrictAccessRequestService _requestService;
        private readonly IBudgetCategoryService _budgetCategoryService;
        private readonly IServiceAppointmentService _serviceAppointmentService;
        private readonly ICoordinatorReviewService _reviewService;
        private readonly ICityObjectReservationService _reservationService;
        private readonly Action _navigateToRequestsAction;
        private readonly Action _navigateToStatisticsAction;
        private readonly Action _navigateToBudgetAction;

        private int _prendingRequestsCount;
        public int PendingRequestsCount
        {
            get => _prendingRequestsCount;
            set => SetProperty(ref _prendingRequestsCount, value);
        }
        private decimal _totalBudget;
        public decimal TotalBudget
        {
            get => _totalBudget;
            set => SetProperty(ref _totalBudget, value);
        }
        private int _activeServicesCount;
        public int ActiveServicesCount
        {
            get => _activeServicesCount;
            set => SetProperty(ref _activeServicesCount, value);
        }
        private double _averageRating;
        public double AverageRating
        {
            get => _averageRating;
            set => SetProperty(ref _averageRating, value);
        }
        private ObservableCollection<CityObjectReservationDto> _recentActivities;
        public ObservableCollection<CityObjectReservationDto> RecentActivities
        {
            get => _recentActivities;
            set => SetProperty(ref _recentActivities, value);
        }
        public ICommand NavigateToRequestsCommand { get; set; }
        public ICommand ScheduleMeetingCommand { get; set; }
        public ICommand NavigateToBudgetCommand { get; set; }
        public HomePageViewModel(long coordinatorId, IDistrictAccessRequestService requestService, IBudgetCategoryService budgetCategoryService, IServiceAppointmentService serviceAppointmentService, ICoordinatorReviewService reviewService, ICityObjectReservationService reservationService, Action navigateToRequestsAction, Action navigateToStatisticsAction, Action navigateToBudgetAction)
        {
            _coordinatorId = coordinatorId;
            _requestService = requestService;
            _budgetCategoryService = budgetCategoryService;
            _serviceAppointmentService = serviceAppointmentService;
            _reviewService = reviewService;
            _reservationService = reservationService;
            _navigateToRequestsAction = navigateToRequestsAction;
            _navigateToStatisticsAction = navigateToStatisticsAction;
            _navigateToBudgetAction = navigateToBudgetAction;
            NavigateToBudgetCommand = new RelayCommand(NavigateToBudget);
            ScheduleMeetingCommand = new RelayCommand(ScheduleMeeting);
            NavigateToRequestsCommand = new RelayCommand(NavigateToRequests);
            LoadData();
        }
        private void LoadData()
        {
            PendingRequestsCount = _requestService.GetCount(_coordinatorId);
            TotalBudget = _budgetCategoryService.GetTotalBudgetForCoordinator(_coordinatorId);
            ActiveServicesCount = _serviceAppointmentService.GetAppointmentsCount(_coordinatorId);
            AverageRating = _reviewService.GetAverageRatingForCoordinator(_coordinatorId);
            var recentReservations = _reservationService.GetRecentReservationsForCoordinator(_coordinatorId);
            RecentActivities = new ObservableCollection<CityObjectReservationDto>(recentReservations);
        }
        private void NavigateToRequests(object? parameter)
        {
            _navigateToRequestsAction?.Invoke();
        }
        private void ScheduleMeeting(object? parameter)
        {
            var scheduleDialog = new Views.Coordinator.Pages.ScheduleDialog(_coordinatorId);
            scheduleDialog.ShowDialog();
            _navigateToStatisticsAction?.Invoke();
        }
        private void NavigateToBudget(object? parameter)
        {
            _navigateToBudgetAction?.Invoke();
        }
    }
}
