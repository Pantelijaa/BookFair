using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public enum AccessRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class BuildingAccessRequest
    {
        public long Id { get; private set; }
        public User Resident { get; private set; }
        public Building Building { get; private set; }
        public int ApartmentNumber { get; private set; }
        public DateOnly CreatedAt { get; private set; }
        public AccessRequestStatus Status { get; private set; }
        public string RejectionReason { get; private set; }

        // Konstruktor za čitanje iz baze (sa id-em)
        public BuildingAccessRequest(long id, User resident, Building building, int apartmentNumber, DateOnly createdAt, AccessRequestStatus status, string rejectionReason)
        {
            Id = id;
            Resident = resident;
            Building = building;
            ApartmentNumber = apartmentNumber;
            CreatedAt = createdAt;
            Status = status;
            RejectionReason = rejectionReason;
        }

        // Konstruktor za kreiranje novog zahteva
        public BuildingAccessRequest(User resident, Building building, int apartmentNumber)
        {
            Id = 0;
            Resident = resident;
            Building = building;
            ApartmentNumber = apartmentNumber;
            CreatedAt = DateOnly.FromDateTime(DateTime.Now);
            Status = AccessRequestStatus.Pending;
            RejectionReason = string.Empty;
        }

        public void Approve()
        {
            if (Status != AccessRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be accepted.");
            }
            Status = AccessRequestStatus.Approved;
        }

        public void Reject(string reason)
        {
            if (Status != AccessRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be rejected.");
            }

            Status = AccessRequestStatus.Rejected;
            RejectionReason = reason;
        }
    }
}
