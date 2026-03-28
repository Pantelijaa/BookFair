using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class Building
    {
        public long Id { get; private set; }
        public Address Address { get; private set; }
        public Neighborhood Neighborhood { get; private set; }
    }
}
