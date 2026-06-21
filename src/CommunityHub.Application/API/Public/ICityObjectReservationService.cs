using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface ICityObjectReservationService
    {
        bool Reserve(CityObjectDto reservation, DateOnly reservationDateStart, DateOnly reservationDateEnd);
        List<CityObjectReservationDto> GetReservationsByCoordinator(long coordinatorId);
        List<CityObjectReservationDto> GetRecentReservationsForCoordinator(long coordinatorId);
    }
}
