using System;

namespace CommunityHub.Application.API.Dtos
{
    public class DistrictAccessRequestDto
    {
        public long Id { get; set; }
        public long CitizenId { get; set; }
        public string CitizenFirstName { get; set; }
        public string CitizenLastName { get; set; }
        public long AddressId { get; set; }
        public string AddressName { get; set; }
        public int AddressNumber { get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Status { get; set; } // "Pending", "Approved", "Rejected"
        public DateTime CreatedAt { get; set; }
        public string? RejectionReason { get; set; }
    }

    public class DistrictJoinResultDto
    {
        public bool Success { get; set; }
        public bool IsAutoJoined { get; set; }
        public string Message { get; set; }
    }
}