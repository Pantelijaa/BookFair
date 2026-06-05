using System;
using System.Collections.Generic;
using System.Text;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingMembershipService
    {
        void AddResidentToBuilding(AddResidentToBuildingDto dto);
        List<BuildingMembershipDto> GetResidentsInBuilding(long buildingId);

        bool IsApartmentOccupied(long buildingId, int apartmentNumber);

        int GetResidentCount(long buildingId);

        List<ResidentMembershipDto> GetMembershipsByResident(long residentId);
    }
}
