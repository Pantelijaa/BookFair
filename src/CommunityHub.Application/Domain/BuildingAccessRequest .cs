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
        public long ResidentId { get; private set; }
        public long BuildingId { get; private set; }
        public int ApartmentNumber { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public AccessRequestStatus Status { get; private set; }
        public string RejectionReason { get; private set; }

        // Konstruktor za čitanje iz baze (sa id-em)
        public BuildingAccessRequest(long id, long residentId, long buildingId, int apartmentNumber, DateTime createdAt, AccessRequestStatus status, string rejectionReason)
        {
            Id = id;
            ResidentId = residentId;
            BuildingId = buildingId;
            ApartmentNumber = apartmentNumber;
            CreatedAt = createdAt;
            Status = status;
            RejectionReason = rejectionReason;
        }

        // Konstruktor za kreiranje novog zahteva
        public BuildingAccessRequest(long residentId, long buildingId, int apartmentNumber)
        {
            Id = 0;
            ResidentId = residentId;
            BuildingId = buildingId;
            ApartmentNumber = apartmentNumber;
            CreatedAt = DateTime.Now;
            Status = AccessRequestStatus.PendingApproval;
            RejectionReason = string.Empty;
        }

        public void Accept()
        {
            Status = AccessRequestStatus.Accepted;
        }

        public void Reject(string reason = "")
        {
            Status = AccessRequestStatus.Rejected;
            RejectionReason = reason;
        }
    }
}
