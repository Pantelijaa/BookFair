namespace CommunityHub.Application.Core.Domain
{

    public enum DistrictAccessRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class DistrictAccessRequest
    {
        public long Id { get; set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public DistrictAccessRequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string? RejectionReason { get; private set; }

        public DistrictAccessRequest(long id, long citizenId, long districtId,
            DistrictAccessRequestStatus status, DateTime createdAt, string? rejectionReason = null)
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
            Status = DistrictAccessRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            RejectionReason = null;
        }

        public void Approve()
        {
            Status = DistrictAccessRequestStatus.Approved;
        }

        public void Reject(string reason)
        {
            Status = DistrictAccessRequestStatus.Rejected;
            RejectionReason = reason;
        }

        public bool CanBeDeleted()
        {
            return Status == DistrictAccessRequestStatus.Pending;
        }
    }
}