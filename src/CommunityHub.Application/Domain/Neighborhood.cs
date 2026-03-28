using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Neighborhood
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public City City { get; private set; }

        public Neighborhood(long id, string name, City city)
        {
            Id = id;
            Name = name;
            City = city;
        }

        public Neighborhood(string name, City city) 
        {
            Id = 0;
            Name = name;
            City = city;
        }
    }
}
