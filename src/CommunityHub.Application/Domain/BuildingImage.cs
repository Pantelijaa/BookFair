using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class BuildingImage
    {
        public long Id { get; private set; }
        public Building Building { get; private set; }
        public string Url { get; private set; }

        public BuildingImage(long id,Building building, string url)
        {
            Id = id;
            Building = building;
            Url = url;
        }

        public BuildingImage(string url) 
        {
            Id = 0;
            Building = null!;
            Url = url;
        }
    }
}
