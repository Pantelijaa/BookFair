using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Coordinator
{
    public class ReviewServicerDialogViewModel : ViewModelBase
    {
        private readonly IServiceReviewService _reviewService;
        private readonly IServiceAppointmentService _serviceAppointmentService;
        private readonly ServiceAppointmentDto _appointmentDto;

        private int _qualityRating;
        private int _communicationRating;
        private string _comment;

        public int QualityRating
        {
            get => _qualityRating;
            set
            {
                _qualityRating = value;
                OnPropertyChanged();
            }
        }
        public int CommunicationRating
        {
            get => _communicationRating;
            set
            {
                _communicationRating = value;
                OnPropertyChanged();
            }
        }
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged();
            }
        }
        public ServiceAppointmentDto Appointment
        {
            get => _appointmentDto;
        }

        public ICommand OkCommand { get; set; }

        public ReviewServicerDialogViewModel(IServiceReviewService reviewService, IServiceAppointmentService serviceAppointmentService, long ServiceAppointmentId)
        {
            _reviewService = reviewService;
            _serviceAppointmentService = serviceAppointmentService;
            _appointmentDto = _serviceAppointmentService.GetById(ServiceAppointmentId);
            OkCommand = new RelayCommand(SubmitReview);
        }
        private void SubmitReview(object parameter)
        {
            var reviewDto = new ServiceReviewDto
            {
                ServiceAppointmentId = _appointmentDto.Id,
                Comment = _comment,
                QualityRating = _qualityRating,
                CommunicationRating = _communicationRating
            };
            _reviewService.AddServiceReview(reviewDto);
        }
    }
}
