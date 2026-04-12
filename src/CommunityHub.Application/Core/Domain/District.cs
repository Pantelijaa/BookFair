using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class District
    {
        public long Id { get; set; }
        public User Coordinator { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public List<Street>? DistrictStreets { get; private set; }
        public City City { get; internal set; }
        public List<DistrictImage> Images { get; private set; }
        public decimal Budget { get; private set; }

        public District(long id, User coordinator, string name, string description, List<Street>? districtStreets, City city, List<DistrictImage> images)
        {
            Id = id;
            Coordinator = coordinator;
            Name = name;
            Description = description;
            DistrictStreets = districtStreets;
            City = city;
            Images = images;
            Budget = 0;
        }
        public District(string name, string description, List<Street>? districtStreets, City city, List<DistrictImage> images)
        {
            Id = 0;
            Coordinator = null!;
            Name = name;
            Description = description;
            DistrictStreets = districtStreets;
            City = city;
            Images = images;
            Budget = 0;
        }

    }
}
