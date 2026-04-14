using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingMembershipRepository
    {
        long Insert(BuildingMembership membership);
        List<BuildingMembership> GetAllByBuildingId(long buildingId);
        bool IsApartmentOccupied(long buildingId, int apartmentNumber);
    }
}
