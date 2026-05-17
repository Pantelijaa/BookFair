using System;
using System.Collections.Generic;
using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class ServiceAppointmentService : IServiceAppointmentService
    {
        private readonly IServiceAppointmentRepository _serviceAppointmentRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IPriceRepository _priceRepository;
        private readonly IMapper _mapper;

        public ServiceAppointmentService(
            IServiceAppointmentRepository serviceAppointmentRepository,
            IServiceRepository serviceRepository,
            IPriceRepository priceRepository,
            IMapper mapper)
        {
            _serviceAppointmentRepository = serviceAppointmentRepository;
            _serviceRepository = serviceRepository;
            _priceRepository = priceRepository;
            _mapper = mapper;
        }

        public (bool, bool) ScheduleAppointment(ServiceAppointmentDto dto)
        {
            DateOnly date = DateOnly.FromDateTime(DateTime.UtcNow);
            bool isProviderAvailable = false;
            for (int i = 0; i < 30; i++)
            {
                if (CheckIfProviderAvailable(dto.ProviderId, date))
                {
                    isProviderAvailable = true;
                    break;
                }
                date = date.AddDays(1);
            }
            bool isPriceChanged = false;
            if (isProviderAvailable) 
            {
                isPriceChanged = HasPriceChanged(dto.ServiceId, date);
                var appointment = new ServiceAppointment(dto.Id, dto.ServiceId, dto.CoordinatorId, date, dto.DurationHours,0);
                _serviceAppointmentRepository.Insert(appointment);
            }
            return (isProviderAvailable, isPriceChanged); // Return a tuple indicating availability and price change status
        }

        public List<ServiceAppointmentDto> GetAppointmentsForCoordinator(long coordinatorId)
        {
            var appointments = _serviceAppointmentRepository.GetAllForCoordinator(coordinatorId);
            return _mapper.Map<List<ServiceAppointmentDto>>(appointments);
        }

        private bool CheckIfProviderAvailable(long providerId, DateOnly date)
        {
            var existingAppointments = _serviceAppointmentRepository.GetByProviderAndDate(providerId, date);
            if(existingAppointments.FirstOrDefault() != null && existingAppointments.FirstOrDefault().Service.PaymentType == PaymentType.PerService)
            {
                return false;
            }
            return CheckNumberOfHoursForDate(existingAppointments) < 12; // Assuming a maximum of 12 hours per day
        }
        private int CheckNumberOfHoursForDate(List<ServiceAppointment> appointments)
        {
            int totalHours = 0;
            foreach (var appointment in appointments)
            {
                totalHours += appointment.DurationHours ?? 0;
            }
            return totalHours;
        }

        private bool HasPriceChanged(long serviceId, DateOnly date)
        {
            var service = _serviceRepository.GetByProviderId(serviceId);
            if (service == null)
                return true; // Consider it changed if service not found

            var prices = _priceRepository.GetByServiceId(serviceId);
            var validPrice = prices.FirstOrDefault(p => p.ValidFrom <= date && p.ValidTo >= date);
            
            if (validPrice == null)
                return true; // Price changed if no valid price found
            
            return false;
        }
    }
}
