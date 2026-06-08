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
    public class ReReviewServiceDialogViewModel : ViewModelBase
    {
        private readonly IServiceReviewService _reviewService;
        private readonly IServiceAppointmentService _serviceAppointmentService;
        private readonly ServiceAppointmentDto _appointmentDto;
        private readonly ServiceReviewDto _reviewDto;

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

        public ReReviewServiceDialogViewModel(IServiceReviewService reviewService, IServiceAppointmentService serviceAppointmentService, long ServiceAppointmentId, long ServiceReviewId)
        {
            _reviewService = reviewService;
            _serviceAppointmentService = serviceAppointmentService;
            _appointmentDto = _serviceAppointmentService.GetById(ServiceAppointmentId);
            _reviewDto = _reviewService.GetById(ServiceReviewId);
            OkCommand = new RelayCommand(SubmitReview);
        }
        private void SubmitReview(object parameter)
        {
            var reviewDto = new ServiceReviewDto
            {
                Id = _reviewDto.Id,
                ServiceAppointmentId = _appointmentDto.Id,
                Comment = _comment,
                QualityRating = _qualityRating,
                CommunicationRating = _communicationRating
            };
            _reviewService.UpdateServiceReview(reviewDto);
        }
    }
}
