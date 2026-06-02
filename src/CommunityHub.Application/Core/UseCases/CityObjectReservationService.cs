using System;
using System.Collections.Generic;
using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class CityObjectReservationService //: ICityObjectReservationService
    {
        private readonly ICityObjectReservationRepository _repository;
        private readonly IMapper _mapper;

        public CityObjectReservationService(ICityObjectReservationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public bool Reserve(CityObjectReservation reservation)
        {
            DateOnly originalDate = reservation.ReservationDateStart;
            List<CityObjectReservation> existingReservations = _repository.GetHistoryForCityObject(reservation.CityObjectId, reservation.DistrictId);

            reservation.Reserve(existingReservations);

            return originalDate == reservation.ReservationDateStart;
        }
    }
}
