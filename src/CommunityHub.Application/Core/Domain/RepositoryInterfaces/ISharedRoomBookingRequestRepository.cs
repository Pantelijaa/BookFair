using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ISharedRoomBookingRequestRepository
    {
        List<SharedRoomBookingRequest> GetAllByBuildingId(long buildingId);
        SharedRoomBookingRequest? GetById(long id);
        long Update(SharedRoomBookingRequest request);
    }
}
