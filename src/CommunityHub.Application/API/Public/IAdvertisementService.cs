using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IAdvertisementService
    {
        long Create(CreateAdvertisementDto dto);
        List<AdvertisementDto> GetMatchingForAd(long advertisementId);
        List<AdvertisementDto> GetActiveByBuildingId(long buildingId);  //Stanar može pregledati sve aktivne oglase na oglasnoj tabli
        List<AdvertisementDto> GetAllArchivedInBuilding(long buildingId);
        void Archive(long advertisementId);

        //2.4

        List<TimeSlotDto> GetAvailableTimeSlotsForMatchingAd(long targetAdId, long myAdId); //Slobodni termini ciljnog oglasa u preseku opsega datuma oba oglasa
        void BookTimeslots(List<long> timeslotIds, long myAdvertisementId, long partnerAdvertisementId);//Zauzima odabrane termine i vezuje ih za oglas koji zakazuje
        List<BookedTimeslotDto> GetBookedTimeslotsForMyAd(long myAdvertisementId); //Zauzeti termini na MOJem oglasu s infom o tome ko ih je rezervisao

    }
}
