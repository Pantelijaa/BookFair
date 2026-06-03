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
        private readonly IMapper _mapper;

        public CityObjectReservationService(ICityObjectReservationRepository repository, IMapper mapper)
        {
            _repository = repository;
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
            return reservationDateStart == reservation.ReservationDateStart;
        }
        public List<CityObjectReservationDto> GetReservationsByCoordinator(long coordinatorId)
        {
            var reservations = _repository.GetReservationsByCoordinator(coordinatorId);
            return _mapper.Map<List<CityObjectReservationDto>>(reservations);
        }
    }
}
