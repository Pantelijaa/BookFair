using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class DistrictImage
    {
        public long Id { get; set; }
        public District District { get; internal set; }
        public string Url { get; private set; }

        public DistrictImage(long id, District district, string url)
        {
            Id = id;
            District = district;
            Url = url;
        }
        public DistrictImage(string url)
        {
            Id = 0;
            District = null!;
            Url = url;
        }

    }
}
