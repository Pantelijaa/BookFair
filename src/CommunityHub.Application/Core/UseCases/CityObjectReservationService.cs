using System;
using System.Collections.Generic;
using System.Diagnostics;
using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class CityObjectReservationService : ICityObjectReservationService
    {
        private readonly ICityObjectReservationRepository _repository;
        private readonly ICityObjectRepository _cityObjectRepo;
        private readonly IMapper _mapper;

        public CityObjectReservationService(
            ICityObjectReservationRepository repository,
            ICityObjectRepository cityObjectRepo,
            IMapper mapper)
        {
            _repository = repository;
            _cityObjectRepo = cityObjectRepo;
            _mapper = mapper;
        }

        [Transactional]
        public bool Reserve(CityObjectDto dto, DateOnly reservationDateStart, DateOnly reservationDateEnd)
        {
            var cityObject = _mapper.Map<CityObject>(dto);
            var reservation = cityObject.Reserve(reservationDateStart, reservationDateEnd);

            List<CityObjectReservation> existingReservations = _repository.GetHistoryForCityObject(dto.Id, dto.DistrictId);
            Debug.WriteLine($"Found existing reservations for city object {dto.Id}: {existingReservations.Count}");

            reservation.Reserve(existingReservations);
            _repository.Insert(reservation);

            // Koristimo domensku metodu UpdateLastVisitDate
            var cityObjectDomain = _cityObjectRepo.GetById(dto.Id);
            if (cityObjectDomain != null)
            {
                cityObjectDomain.UpdateLastVisitDate(reservation.ReservationDateStart);
                _cityObjectRepo.UpdateLastVisitDate(dto.Id, reservation.ReservationDateStart);
            }

            return reservationDateStart == reservation.ReservationDateStart;
        }

        public List<CityObjectReservationDto> GetReservationsByCoordinator(long coordinatorId)
        {
            var reservations = _repository.GetReservationsByCoordinator(coordinatorId);
            return _mapper.Map<List<CityObjectReservationDto>>(reservations);
        }
        public List<CityObjectReservationDto> GetRecentReservationsForCoordinator(long coordinatorId)
        {
            var reservations = _repository.GetReservationsByCoordinator(coordinatorId);
            return _mapper.Map<List<CityObjectReservationDto>>(reservations).Where(r => r.ReservationDateEnd <= DateOnly.FromDateTime(DateTime.Now)).ToList();
        }
    }
}
