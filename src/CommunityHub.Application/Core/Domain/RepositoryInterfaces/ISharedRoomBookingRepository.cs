using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ISharedRoomBookingRepository
    {
        long Insert(SharedRoomBooking booking);
        bool IsRoomAvailableInWholeRange(long id, DateOnly startDate, DateOnly endDate);
        List<(DateOnly StartDate, DateOnly EndDate)> FindNextAvailableDates(long roomId, DateOnly originalStart, DateOnly originalEnd);
        List<string> GetFreeDaysInRange(long id, DateOnly startDate, DateOnly endDate);
    }
}
