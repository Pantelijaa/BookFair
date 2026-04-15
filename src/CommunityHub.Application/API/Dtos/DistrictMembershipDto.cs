using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Dtos
{
    public class DistrictMembershipDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long DistrictId { get; set; }
        public long addressId { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public int AddressNumber { get; set; }
        public DateTime JoinDate { get; set; }
    }
}