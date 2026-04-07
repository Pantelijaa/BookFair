using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Apartment
    {
        public long Id { get; private set; }
        public Floor Floor { get; private set; }
        public int Number { get; private set; }

        public Apartment(long id, Floor floor, int number)
        {
            Id = id;
            Floor = floor;
            Number = number;
        }

        public Apartment(Floor floor, int number)
        {
            Id = 0;
            Floor = floor;
            Number = number;
        }
    }
}
