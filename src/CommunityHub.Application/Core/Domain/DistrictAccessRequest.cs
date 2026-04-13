using System;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictAccessRequest
    {
        public long Id { get; set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public AccessRequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string? RejectionReason { get; private set; }

        public DistrictAccessRequest(long id, long citizenId, long districtId,
            AccessRequestStatus status, DateTime createdAt, string? rejectionReason = null)
        {
            Id = id;
            CitizenId = citizenId;
            DistrictId = districtId;
            Status = status;
            CreatedAt = createdAt;
            RejectionReason = rejectionReason;
        }

        public DistrictAccessRequest(long citizenId, long districtId)
        {
            Id = 0;
            CitizenId = citizenId;
            DistrictId = districtId;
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