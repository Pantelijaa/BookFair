using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class DistrictStatisticsDto
    {
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public long CoordinatorId { get; set; }
        public int TotalCitizens { get; set; }
        public int NewCitizens { get; set; }
        public int ActiveCitizens { get; set; }
        public int InactiveCitizens { get; set; }
        public int ProminentCitizens { get; set; }
        public int TrustedCitizens { get; set; }
    }
}
