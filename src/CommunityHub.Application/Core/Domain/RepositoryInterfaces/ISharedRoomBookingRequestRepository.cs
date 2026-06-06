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

        //2.5
        long Insert(SharedRoomBookingRequest request); 
        List<SharedRoomBookingRequest> GetAllByResidentId(long residentId);
        void Delete(long requestId);
    }
}
