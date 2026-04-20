using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ISharedRoomRepository
    {
        long Insert(SharedRoom sharedRoom);
        //SharedRoom? GetById(long id);
        //List<SharedRoom> GetAllByManagerId(long managerId);
        //List<SharedRoom> GetAllByBuildingId(long buildingId);
    }
}
