using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public enum SharedRoomBookingRequestStatus
    {
        Pending,
        DateChange,
        Approved,
        Rejected
    }

    public class SharedRoomBookingRequest
    {
        public long Id { get; private set; }
        public SharedRoom SharedRoom { get; private set; }
        public User Resident { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public SharedRoomBookingRequestStatus Status { get; private set; }

        public SharedRoomBookingRequest(long id, SharedRoom sharedRoom, User resident, DateOnly startDate, DateOnly endDate, SharedRoomBookingRequestStatus status)
        {
            CheckDateValidity(startDate, endDate);
            Id = id;
            SharedRoom = sharedRoom;
            Resident = resident;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
        }

        public SharedRoomBookingRequest(SharedRoom sharedRoom, DateOnly startDate, DateOnly endDate)
        {
            CheckDateValidity(startDate, endDate);
            SharedRoom = sharedRoom;
            StartDate = startDate;
            EndDate = endDate;
            Status = SharedRoomBookingRequestStatus.Pending;
        }

        public void Approve()
        {
            Status = SharedRoomBookingRequestStatus.Approved;
        }

        public void Reject()
        {
            Status = SharedRoomBookingRequestStatus.Rejected;
        }

        private void CheckDateValidity(DateOnly startDate, DateOnly endDate)
        {
            if (startDate < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("Start date cannot be in the past.");
            }
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be after end date.");
            }
        }
    }
}
