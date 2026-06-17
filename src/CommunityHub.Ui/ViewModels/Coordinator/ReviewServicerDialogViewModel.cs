using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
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
                OnPropertyChanged(nameof(IsValid));
            }
        }
        public int CommunicationRating
        {
            get => _communicationRating;
            set
            {
                _communicationRating = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsValid));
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
        public bool IsValid
        {
            get
            {
                return QualityRating > 0 && CommunicationRating > 0 && QualityRating <= 5 && CommunicationRating <= 5;
            }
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
            if (!_reviewService.AddServiceReview(reviewDto))
            {
                MessageBox.Show("Serviser nije uspešno ocenjen.");
            }
        }
    }
}
