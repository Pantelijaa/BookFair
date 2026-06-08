using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ITimeSlotRepository
    {
        void InsertMany(List<Timeslot> timeSlots); //bulk insert svih termina za oglas odjednom
        List<Timeslot> GetAvailableByAdInDateRange(long advertisementId, DateOnly rangeStart, DateOnly rangeEnd);
        void BookTimeslots(List<long> timeslotIds, long bookingAdvertisementId);//beleži se da je termin zauzet i drugim stanarima neće biti prikazan kao slobodan
        List<BookedTimeslotDto> GetBookedTimeslotsForAd(long advertisementId); //zauzeti termini , za prikaz ko ih je rezervisao
        List<long> GetAdvertisementIdsByTimeslotIds(List<long> timeslotIds);  
    }
}
