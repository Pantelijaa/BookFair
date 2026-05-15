using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class DistrictNeedsMeetingDto
    {
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Subject { get; set; }

    }
}
