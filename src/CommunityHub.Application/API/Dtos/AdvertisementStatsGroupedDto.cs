using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class AdvertisementStatsGroupedDto
    {
        public string Category { get; set; }
        public int OfferingCount { get; set; }
        public int RequestingCount { get; set; }
    }
}
