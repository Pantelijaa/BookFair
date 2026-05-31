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

        private const int AvailabilitySearchDays = 30;

        public ScheduleAppointmentResultDto ScheduleAppointment(ServiceAppointmentDto dto)
        {
            var existingAppointments = _serviceAppointmentRepository.GetByProviderId(dto.ProviderId);
            var availableDate = ServiceAppointment.FindAvailableDate(existingAppointments,dto.DurationHours, AvailabilitySearchDays);

            if (availableDate is null)
                return new ScheduleAppointmentResultDto { IsProviderAvailable = false };

            bool isPriceChanged = HasPriceChanged(dto.ServiceId, availableDate.Value);
            var appointment = new ServiceAppointment(dto.Id, dto.ServiceId, dto.CoordinatorId, availableDate.Value, dto.DurationHours, 0);
            _serviceAppointmentRepository.Insert(appointment);

            return new ScheduleAppointmentResultDto 
            { 
                IsProviderAvailable = true, 
                IsPriceChanged = isPriceChanged 
            };
        }

        public List<ServiceAppointmentDto> GetAppointmentsForCoordinator(long coordinatorId)
        {
            var appointments = _serviceAppointmentRepository.GetAllForCoordinator(coordinatorId);
            return _mapper.Map<List<ServiceAppointmentDto>>(appointments);
        }

        private bool HasPriceChanged(long serviceId, DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var service = _serviceRepository.GetByProviderId(serviceId);
            if (service == null)
                return true; // Consider it changed if service not found

            var prices = _priceRepository.GetByServiceId(serviceId);
            var priceToday = prices.FirstOrDefault(p => p.ValidFrom <= today && p.ValidTo >= today);
            var validPrice = prices.FirstOrDefault(p => p.ValidFrom <= date && p.ValidTo >= date);
            
            if (validPrice == null)
                return true; // Price changed if no valid price found
            
            return priceToday?.Amount != validPrice?.Amount;
        }
    }
}
