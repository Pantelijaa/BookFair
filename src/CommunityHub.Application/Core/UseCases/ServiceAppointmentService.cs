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
            return (isProviderAvailable, isPriceChanged);
        }

        public List<ServiceAppointmentDto> GetAppointmentsForCoordinator(long coordinatorId)
        {
            var appointments = _serviceAppointmentRepository.GetAllForCoordinator(coordinatorId);
            return _mapper.Map<List<ServiceAppointmentDto>>(appointments);
        }

        private bool CheckIfProviderAvailable(long providerId, DateOnly date)
        {
            var existingAppointments = _serviceAppointmentRepository.GetByProviderAndDate(providerId, date);
            
            // For per-service appointments, provider can only have one per day
            if (HasPerServiceAppointmentOnDate(existingAppointments))
                return false;
            
            // Check if total hours don't exceed the daily limit
            const int MaxHoursPerDay = 12;
            return GetTotalHoursForDate(existingAppointments) < MaxHoursPerDay;
        }

        private bool HasPerServiceAppointmentOnDate(List<ServiceAppointment> appointments)
        {
            return appointments.Any(a => a.Service.PaymentType == PaymentType.PerService);
        }

        private int GetTotalHoursForDate(List<ServiceAppointment> appointments)
        {
            return appointments.Sum(a => a.DurationHours ?? 0);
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
