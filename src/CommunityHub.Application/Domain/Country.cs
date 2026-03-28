using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Country
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Label { get; private set; }
        public List<City>? Cities { get; private set; }

        public Country(long id, string name, string label)
        {
            Id = id;
            Name = name;
            Label = label;
            Cities = null;
        }

        public Country(string name, string label)
        {
            Id = 0;
            Name = name;
            Label = label;
            Cities = null;
        }

        public void AddCity(City city)
        {
            if (Cities == null)
            {
                Cities = new List<City>();
            }

            Cities.Add(city);
            city.Country = this;
        }
    }
}
