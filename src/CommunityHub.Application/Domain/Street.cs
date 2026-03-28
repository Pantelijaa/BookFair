using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Street
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Number { get; private set; }

        public Street(int id, string name, int number)
        {
            Id = id;
            Name = name;
            Number = number;
        }

        public Street(string name, int number)
        {
            Id = 0;
            Name = name;
            Number = number;
        }

    }
}
