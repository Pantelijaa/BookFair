using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Ui.ViewModels.Base;
using CommunityHub.Ui.Views.Coordinator;

namespace CommunityHub.Application.ViewModels
{
    public class ServicePageViewModel : ViewModelBase
    {
        private readonly IServiceService _serviceService;
        private readonly IServiceAppointmentService _serviceAppointmentService;
        private readonly long _userId;
        
        public ObservableCollection<ServiceDto> Services { get; set; }
        public ObservableCollection<ServiceAppointmentDto> ScheduledAppointments { get; set; }
        
        public ICommand ScheduleProviderCommand { get; set; }
        public ICommand RateProviderCommand { get; set; }

        public ServicePageViewModel(IServiceService serviceService, IServiceAppointmentService serviceAppointmentService, long userId)
        {
            _serviceService = serviceService;
            _serviceAppointmentService = serviceAppointmentService;
            _userId = userId;
            Services = new ObservableCollection<ServiceDto>();
            ScheduledAppointments = new ObservableCollection<ServiceAppointmentDto>();
            
            ScheduleProviderCommand = new RelayCommand(ScheduleProvider);
            RateProviderCommand = new RelayCommand(RateProvider);
            
            LoadServices();
            LoadScheduledAppointments();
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

        private void ScheduleProvider(object parameter)
        {
            if (parameter is ServiceDto service)
            {
                int? durationHours = null;
                
                // Only show dialog if payment type is hourly
                if (service.PaymentType == "Po satu")
                {
                    var dialog = new ScheduleServiceDialog();
                    if (dialog.ShowDialog() != true)
                    {
                        return; // User cancelled the dialog
                    }
                    durationHours = dialog.DurationHours ?? 1;
                }

                try
                {
                    var (isProviderAvailable, hasPriceChanged) = _serviceAppointmentService.ScheduleAppointment(new ServiceAppointmentDto
                    {
                        ServiceId = service.Id,
                        CoordinatorId = _userId,
                        DurationHours = durationHours
                    });

                    if (isProviderAvailable)
                    {
                        if(hasPriceChanged)
                        {
                            MessageBox.Show("Servis je zakazan, ali cena se promenila. Proverite detalje servisa.", "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        MessageBox.Show("Servis je uspešno zakazan!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadScheduledAppointments(); // Refresh the appointments list
                    }
                    else
                    {
                        MessageBox.Show("Nije moguće zakazati servis.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri zakazivanju: " + ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Izaberi servis.");
            }
        }

        private void RateProvider(object parameter)
        {
            if (parameter is ServiceAppointmentDto appointment)
            {
                // TODO: Implement rating logic
            }
        }
    }
}
