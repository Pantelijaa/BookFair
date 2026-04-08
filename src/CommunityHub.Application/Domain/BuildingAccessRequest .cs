using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public enum AccessRequestStatus
    {
        PendingApproval,
        Accepted,
        Rejected
    }

    public class BuildingAccessRequest
    {
        public long Id { get; private set; }
        public User Resident { get; private set; }
        public Building Building { get; private set; }
        public Apartment Apartment { get; private set; }
        public DateOnly CreatedAt { get; private set; }
        public AccessRequestStatus Status { get; private set; }
        public string RejectionReason { get; private set; }

        // Konstruktor za čitanje iz baze (sa id-em)
        public BuildingAccessRequest(long id, User resident, Building building, Apartment apartment, DateOnly createdAt, AccessRequestStatus status, string rejectionReason)
        {
            Id = id;
            Resident = resident;
            Building = building;
            Apartment = apartment;
            CreatedAt = createdAt;
            Status = status;
            RejectionReason = rejectionReason;
        }

        // Konstruktor za kreiranje novog zahteva
        public BuildingAccessRequest(User resident, Building building, Apartment apartment)
        {
            Id = 0;
            Resident = resident;
            Building = building;
            Apartment = apartment;
            CreatedAt = DateOnly.FromDateTime(DateTime.Now);
            Status = AccessRequestStatus.PendingApproval;
            RejectionReason = string.Empty;
        }

        public void Accept()
        {
            Status = AccessRequestStatus.Accepted;
        }

        public void Reject(string reason)
        {
            Status = AccessRequestStatus.Rejected;
            RejectionReason = reason;
        }
    }
}
