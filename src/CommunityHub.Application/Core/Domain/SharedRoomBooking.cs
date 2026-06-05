using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class SharedRoomBooking
    {
        public long Id { get; private set; }
        public SharedRoom SharedRoom { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }

        public SharedRoomBooking(SharedRoom sharedRoom, DateOnly startDate, DateOnly endDate)
        {
            if (sharedRoom is null)
            {
                throw new ArgumentNullException(nameof(sharedRoom));
            }
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be after end date.");
            }
            if (sharedRoom.RentType == SharedRoomRentType.OneDay && startDate != endDate)
            {
                throw new ArgumentException("This room can only be rented for a single day.");
            }
            SharedRoom = sharedRoom;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
