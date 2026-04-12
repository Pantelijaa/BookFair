using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class Street
    {
        public long Id {  get; set; }
        public string Name { get; private set; }
        public int StartNumber { get; private set; }
        public int EndNumber { get; private set; }

        public Street(long id, string name, int startNumber, int endNumber)
        {
            Id = id;
            Name = name;
            StartNumber = startNumber;
            EndNumber = endNumber;
        }
        public Street(string name,int startNumber, int endNumber) {
            Id = 0;
            Name = name;
            StartNumber = startNumber;
            EndNumber = endNumber;
        }

    }
}
