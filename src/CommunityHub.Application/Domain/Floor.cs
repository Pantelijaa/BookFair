using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Floor
    {
        public long Id { get; private set; }
        public Building Building { get; private set; }
        public int Number { get; private set; }
        public List<Apartment> Apartments { get; private set; }

        public Floor(int number, List<Apartment> apartments) 
        {
            Id = 0;
            Building = null!;
            Number = number;
            Apartments = apartments;
        }

        public Floor(long id, Building building, int number, List<Apartment> apartments)
        {
            Id = id;
            Building = building;
            Number = number;
            Apartments = apartments;
        }

        public Floor(int number, Building building, List<Apartment> apartments)
        {
            Id = 0;
            Building = building;
            Number = number;
            Apartments = apartments;
        }
    }
}
