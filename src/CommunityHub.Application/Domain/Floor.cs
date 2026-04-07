using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Floor
    {
        public long Id { get; private set; }
        public int Number { get; private set; }
        public List<Apartment> Apartments { get; private set; }
        public Building Building { get; private set; }

        public Floor(long id, int number, List<Apartment> apartments, Building building)
        {
            Id = id;
            Number = number;
            Apartments = apartments;
            Building = building;
        }

        public Floor(int number, List<Apartment> apartments, Building building)
        {
            Id = 0;
            Number = number;
            Apartments = apartments;
            Building = building;
        }
    }
}
