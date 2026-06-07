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

        /// <summary>Trenutni (predloženi) opseg datuma.</summary>
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }

        /// <summary>
        /// Originalni opseg koji je stanar zadao pri kreiranju zahtjeva.
        /// Popunjava se samo kad manager promijeni termin (status DateChange).
        /// Null = termin još nije promijenjen.
        /// </summary>
        public DateOnly? OriginalStartDate { get; private set; }
        public DateOnly? OriginalEndDate { get; private set; }

        public SharedRoomBookingRequestStatus Status { get; private set; }

        public SharedRoomBookingRequest(long id, SharedRoom sharedRoom, User resident,
            DateOnly startDate, DateOnly endDate,
            SharedRoomBookingRequestStatus status,
            DateOnly? originalStartDate = null, DateOnly? originalEndDate = null)
        {
            Id = id;
            SharedRoom = sharedRoom;
            Resident = resident;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            OriginalStartDate = originalStartDate;
            OriginalEndDate = originalEndDate;
        }

        public SharedRoomBookingRequest(SharedRoom sharedRoom, DateOnly startDate, DateOnly endDate)
        {
            CheckDateValidity(startDate, endDate);
            SharedRoom = sharedRoom;
            StartDate = startDate;
            EndDate = endDate;
            Status = SharedRoomBookingRequestStatus.Pending;
        }

        /// <summary>
        /// Manager mijenja termin. Čuva originalni opseg ako još nije sačuvan,
        /// upisuje novi predloženi i postavlja status DateChange.
        /// </summary>
        public void ProposeNewDates(DateOnly newStart, DateOnly newEnd)
        {
            if (!SharedRoom.IsMultipleDaysRent())
            {
                throw new InvalidOperationException("Cannot propose new dates for a single-day booking request.");
            }
            // Sačuvaj original samo prvi put (može biti više predloga)
            if (OriginalStartDate == null)
            {
                OriginalStartDate = StartDate;
                OriginalEndDate = EndDate;
            }
            StartDate = newStart;
            EndDate = newEnd;
            Status = SharedRoomBookingRequestStatus.DateChange;
        }

        public void ApproveSingleDayRequestOnNewDate(DateOnly date)
        {
            if (SharedRoom.IsSingleDayRent())
            {
                CheckDateValidity(date, date);
                StartDate = date;
                EndDate = date;
                Status = SharedRoomBookingRequestStatus.Approved;
            }
            else
            {
                throw new InvalidOperationException("Cannot assign single day date to a multi-day booking request.");
            }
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
                throw new ArgumentException("Start date cannot be in the past.");
            if (startDate > endDate)
                throw new ArgumentException("Start date cannot be after end date.");
        }
    }
}