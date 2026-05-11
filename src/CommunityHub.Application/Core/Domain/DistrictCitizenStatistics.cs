using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictCitizenStatistics
    {
        public District District { get; set; }
        public User Coordinator { get; set; }
        public int NewCitizens { get; set; }
        public int ActiveCitizens { get; set; }
        public int InactiveCitizens { get; set; }
        public int ProminentCitizens { get; set; }
        public int TrustedCitizens { get; set; }

        public DistrictCitizenStatistics(District district, User coordinator, int newCitizens, int activeCitizens, int inactiveCitizens, int prominentCitizens, int trustedCitizens)
        {
            District = district;
            Coordinator = coordinator;
            NewCitizens = newCitizens;
            ActiveCitizens = activeCitizens;
            InactiveCitizens = inactiveCitizens;
            ProminentCitizens = prominentCitizens;
            TrustedCitizens = trustedCitizens;
        }
        public DistrictCitizenStatistics(int newCitizens, int activeCitizens, int inactiveCitizens, int prominentCitizens, int trustedCitizens)
        {
            District = null!;
            Coordinator = null!;
            NewCitizens = newCitizens;
            ActiveCitizens = activeCitizens;
            InactiveCitizens = inactiveCitizens;
            ProminentCitizens = prominentCitizens;
            TrustedCitizens = trustedCitizens;
        }
    }
}
