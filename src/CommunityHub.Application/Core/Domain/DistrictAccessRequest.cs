using System;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictAccessRequest
    {
        public long Id { get; set; }
        public Citizen Citizen { get; set; }
        public District District { get; set; }
        public AccessRequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string? RejectionReason { get; private set; }

        public DistrictAccessRequest(long id, Citizen citizen, District district,
            AccessRequestStatus status, DateTime createdAt, string? rejectionReason = null)
        {
            Id = id;
            Citizen = citizen;
            District = district;
            Status = status;
            CreatedAt = createdAt;
            RejectionReason = rejectionReason;
        }

        public DistrictAccessRequest(Citizen citizen, District district)
        {
            Id = 0;
            Citizen = citizen;
            District = district;
            Status = AccessRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            RejectionReason = null;
        }

        public void Approve()
        {
            Status = AccessRequestStatus.Accepted;
        }

        public void Reject(string reason)
        {
            Status = AccessRequestStatus.Rejected;
            RejectionReason = reason;
        }

        public bool CanBeDeleted()
        {
            return Status == AccessRequestStatus.Pending;
        }
    }
}