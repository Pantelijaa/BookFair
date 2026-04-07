using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Apartment
    {
        public long Id { get; private set; }
        public int Number { get; private set; }
        public Floor Floor { get; private set; }

        public Apartment(long id, int number, Floor floor)
        {
            Id = id;
            Number = number;
            Floor = floor;
        }

        public Apartment(int number, Floor floor)
        {
            Id = 0;
            Number = number;
            Floor = floor;
        }
    }
}
