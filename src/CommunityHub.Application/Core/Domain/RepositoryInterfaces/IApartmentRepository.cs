using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IApartmentRepository
    {
        void Insert(Apartment apt, long floorId);
        int? GetFloorNumber(long buildingId, int apartmentNumber);
    }
}
