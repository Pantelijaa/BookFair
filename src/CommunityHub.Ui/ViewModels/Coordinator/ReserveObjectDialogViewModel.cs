using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class ReserveObjectDialogViewModel : ViewModelBase
    {
        private readonly ICityObjectReservationService _reservationService;
        private CityObjectDto _cityObject;
        private DateTime _startDate;
        private DateTime _endDate;
        public DateTime StartDate
        {
            get => _startDate;
            set {
                SetProperty(ref _startDate, value);
                OnPropertyChanged(nameof(IsDateValid));
            }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set {
                SetProperty(ref _endDate, value);
                OnPropertyChanged(nameof(IsDateValid));
            }
        }
        public CityObjectDto CityObject
        {
            get => _cityObject;
            set => SetProperty(ref _cityObject, value);
        }
        public bool IsDateValid => StartDate <= EndDate && StartDate >= DateTime.Now.AddDays(-1);
        public ICommand ScheduleCommand { get; }
        public ReserveObjectDialogViewModel(ICityObjectReservationService reservationService, CityObjectDto cityObject)
        {
            _reservationService = reservationService;
            _cityObject = cityObject;
            ScheduleCommand = new RelayCommand(Schedule);
            _startDate = DateTime.Now;
            EndDate = DateTime.Now.AddDays(1);
        }

        private void Schedule(object parameter)
        {
            _reservationService.Reserve(CityObject, DateOnly.FromDateTime(StartDate), DateOnly.FromDateTime(EndDate));
        }
    }
}
