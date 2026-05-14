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
        void Archive(long advertisementId);
    }
}
