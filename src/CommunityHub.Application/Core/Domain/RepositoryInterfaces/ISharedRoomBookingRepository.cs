using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ISharedRoomBookingRepository
    {
        long Insert(SharedRoomBooking booking);
        bool IsRoomAvailable(long roomId, DateOnly startDate, DateOnly endDate);
    }
}
