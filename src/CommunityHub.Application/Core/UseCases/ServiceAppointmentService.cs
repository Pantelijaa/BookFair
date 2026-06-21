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

        public int GetAppointmentsCount(long coordinatorId)
        {
            return _serviceAppointmentRepository.GetAllForCoordinator(coordinatorId).Where(a => a.ScheduledDate >= DateOnly.FromDateTime(DateTime.UtcNow)).Count();
        }
        public ScheduleAppointmentResultDto ScheduleAppointment(ServiceAppointmentDto dto)
        {
            var existingAppointments = _serviceAppointmentRepository.GetByProviderId(dto.ProviderId);
            var availableDate = ServiceAppointment.FindAvailableDate(existingAppointments,dto.DurationHours, AvailabilitySearchDays);
            var service = _serviceRepository.GetByProviderId(dto.ServiceId);
            var prices = _priceRepository.GetByServiceId(dto.ServiceId);
            if (availableDate is null)
                return new ScheduleAppointmentResultDto { IsProviderAvailable = false };

            bool isPriceChanged = ServiceAppointment.HasPriceChanged(availableDate.Value, service, prices);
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

        public ServiceAppointmentDto GetById(long id)
        {
            var appointment = _serviceAppointmentRepository.GetById(id);
            return _mapper.Map<ServiceAppointmentDto>(appointment);
        }
    }
}
