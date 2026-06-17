using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator;
using CommunityHub.Ui.Views.Coordinator.Pages;

namespace CommunityHub.Application.ViewModels
{
    public class ServicePageViewModel : ViewModelBase
    {
        private readonly IServiceService _serviceService;
        private readonly IServiceAppointmentService _serviceAppointmentService;
        private readonly IServiceReviewService _reviewService;
        private readonly long _userId;
        
        private ObservableCollection<ServiceDto> _services;
        public ObservableCollection<ServiceDto> Services
        {
            get => _services;
            set => SetProperty(ref _services, value);
        }

        private ObservableCollection<ServiceAppointmentDto> _scheduledAppointments;
        public ObservableCollection<ServiceAppointmentDto> ScheduledAppointments
        {
            get => _scheduledAppointments;
            set => SetProperty(ref _scheduledAppointments, value);
        }
        private ObservableCollection<ServiceReviewDto> _serviceReviews;
        public ObservableCollection<ServiceReviewDto> ServiceReviews
        {
            get => _serviceReviews;
            set => SetProperty(ref _serviceReviews, value);
        }

        public ICommand ScheduleProviderCommand { get; set; }
        public ICommand RateProviderCommand { get; set; }
        public ICommand ReRateProviderCommand { get; set; }

        public ServicePageViewModel(IServiceService serviceService, IServiceAppointmentService serviceAppointmentService, IServiceReviewService reviewService, long userId)
        {
            _serviceService = serviceService;
            _serviceAppointmentService = serviceAppointmentService;
            _reviewService = reviewService;
            _userId = userId;
            _services = new ObservableCollection<ServiceDto>();
            _scheduledAppointments = new ObservableCollection<ServiceAppointmentDto>();
            _serviceReviews = new ObservableCollection<ServiceReviewDto>();
            ScheduleProviderCommand = new RelayCommand(ScheduleProvider);
            RateProviderCommand = new RelayCommand(RateProvider);
            ReRateProviderCommand = new RelayCommand(ReRateProvider);
            LoadServices();
            LoadScheduledAppointments();
            LoadServiceReviews();
        }

        private void LoadServices()
        {
            try
            {
                var services = _serviceService.GetServicesByCoordinatorId(_userId);
                Services = new ObservableCollection<ServiceDto>(services);
            }
            catch (Exception ex)
            {
                // Handle error
            }
        }

        private void LoadScheduledAppointments()
        {
            try
            {
                var appointments = _serviceAppointmentService.GetAppointmentsForCoordinator(_userId);
                ScheduledAppointments = new ObservableCollection<ServiceAppointmentDto>(appointments);
            }
            catch (Exception ex)
            {
                // Handle error
            }
        }
        private void LoadServiceReviews()
        {
            try
            {
                var reviews = _reviewService.GetReviewsForCoordinator(_userId);
                ServiceReviews = new ObservableCollection<ServiceReviewDto>(reviews);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ScheduleProvider(object parameter)
        {
            if (parameter is not ServiceDto service)
            {
                MessageBox.Show("Izaberi servis.");
                return;
            }

            if (!TryGetDurationForService(service, out int? durationHours))
                return; // User cancelled the dialog

            ScheduleService(service, durationHours);
            LoadScheduledAppointments();
        }

        private bool TryGetDurationForService(ServiceDto service, out int? durationHours)
        {
            durationHours = null;
            
            // Only show dialog if payment type is hourly
            if (service.PaymentType == "Po satu")
            {
                var dialog = new ScheduleServiceDialog();
                if (dialog.ShowDialog() != true)
                    return false; // User cancelled
                
                durationHours = dialog.DurationHours ?? 1;
            }

            return true;
        }

        private void ScheduleService(ServiceDto service, int? durationHours)
        {
            try
            {
                var scheduleAppointmentResult = _serviceAppointmentService.ScheduleAppointment(
                    new ServiceAppointmentDto
                    {
                        ServiceId = service.Id,
                        ProviderId = service.ProviderId,
                        CoordinatorId = _userId,
                        DurationHours = durationHours
                    });

                if (scheduleAppointmentResult.IsProviderAvailable)
                    HandleSchedulingSuccess(scheduleAppointmentResult.IsPriceChanged);
                else
                    ShowError("Nije moguće zakazati servis.");
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri zakazivanju: {ex.Message}");
            }
        }

        private void HandleSchedulingSuccess(bool hasPriceChanged)
        {
            if (hasPriceChanged)
            {
                MessageBox.Show(
                    "Servis je zakazan, ali cena se promenila. Proverite detalje servisa.",
                    "Obaveštenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            MessageBox.Show("Servis je uspešno zakazan!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadScheduledAppointments(); // Refresh the appointments list
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void RateProvider(object parameter)
        {
            if (parameter is ServiceAppointmentDto appointment)
            {
                var dialog = new ReviewServicerDialog(_reviewService, _serviceAppointmentService, appointment.Id);
                dialog.ShowDialog();
                LoadServiceReviews(); // Refresh reviews after rating
            }
            else
            {
                MessageBox.Show("Izaberi zakazani servis za ocenjivanje.");
            }
        }

        private void ReRateProvider(object parameter)
        {
            if (parameter is ServiceReviewDto review)
            {
                var dialog = new ReReviewServiceDialog(_reviewService, _serviceAppointmentService, review.ServiceAppointmentId, review.Id);
                dialog.ShowDialog();
                LoadServiceReviews(); // Refresh reviews after rating
            }
            else
            {
                MessageBox.Show("Izaberi ocenu za ponovno ocenjivanje.");
            }
        }
    }
}
