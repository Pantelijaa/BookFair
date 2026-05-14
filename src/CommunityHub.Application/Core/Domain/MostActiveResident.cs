using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class MostActiveResident
    {
        public long Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public int ActivityCount { get; private set; }

        public MostActiveResident(long id, string firstName, string lastName, int activityCount)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            ActivityCount = activityCount;
        }
    }
}
