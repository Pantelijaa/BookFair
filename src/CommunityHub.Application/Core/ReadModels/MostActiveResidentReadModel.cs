using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.ReadModels
{
    public class MostActiveResidentReadModel
    {
        public long Id { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public int ActivityCount { get; }

        public MostActiveResidentReadModel(long id, string firstName, string lastName, int activityCount)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            ActivityCount = activityCount;
        }
    }
}
