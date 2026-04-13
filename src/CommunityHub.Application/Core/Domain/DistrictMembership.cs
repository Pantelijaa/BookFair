using System;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictMembership
    {
        public long Id { get; set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public DateTime JoiningDate { get; private set; }

        public DistrictMembership(long id, long citizenId, long districtId, DateTime joiningDate)
        {
            Id = id;
            CitizenId = citizenId;
            DistrictId = districtId;
            JoiningDate = joiningDate;
        }

        public DistrictMembership(long citizenId, long districtId, DateTime joiningDate)
        {
            Id = 0;
            CitizenId = citizenId;
            DistrictId = districtId;
            JoiningDate = joiningDate;
        }
    }
}