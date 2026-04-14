using System;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictMembership
    {
        public long Id { get; set; }
        public Citizen Citizen { get; set; }
        public District District { get; set; }
        public DateTime JoiningDate { get; private set; }

        public DistrictMembership(long id, Citizen citizen, District district, DateTime joiningDate)
        {
            Id = id;
            Citizen = citizen;
            District = district;
            JoiningDate = joiningDate;
        }

        public DistrictMembership(Citizen citizen, District district, DateTime joiningDate)
        {
            Id = 0;
            Citizen = citizen;
            District = district;
            JoiningDate = joiningDate;
        }
    }
}