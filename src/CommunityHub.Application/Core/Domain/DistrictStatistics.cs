using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictStatistics
    {
        public District District { get; set; }
        public User Coordinator { get; set; }
        public int TotalCitizens     {  get; set; }
        public int NewCitizens { get; set; }
        public int ActiveCitizens { get; set; }
        public int InactiveCitizens { get; set; }
        public int ProminentCitizens { get; set; }
        public int TrustedCitizens { get; set; }

        public DistrictStatistics(District district, User coordinator, int newCitizens, int activeCitizens, int inactiveCitizens, int prominentCitizens, int trustedCitizens)
        {
            District = district;
            Coordinator = coordinator;
            NewCitizens = newCitizens;
            ActiveCitizens = activeCitizens;
            InactiveCitizens = inactiveCitizens;
            ProminentCitizens = prominentCitizens;
            TrustedCitizens = trustedCitizens;
        }
        public DistrictStatistics(int newCitizens, int activeCitizens, int inactiveCitizens, int prominentCitizens, int trustedCitizens)
        {
            District = null!;
            Coordinator = null!;
            NewCitizens = newCitizens;
            ActiveCitizens = activeCitizens;
            InactiveCitizens = inactiveCitizens;
            ProminentCitizens = prominentCitizens;
            TrustedCitizens = trustedCitizens;
        }
        public MeetingSubject? isMeetingNecessary()
        {
            if ((float)NewCitizens / (float)TotalCitizens > 0.5)
            {
                return MeetingSubject.WelcomingNewCitizens;
            }
            if ((float)InactiveCitizens/(float)TotalCitizens>0.5)
            {
                return MeetingSubject.MotivatingInactiveCitizens;
            }
            return null;
        }
    }
}
