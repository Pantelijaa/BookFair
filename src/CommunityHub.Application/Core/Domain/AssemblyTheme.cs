using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class AssemblyTheme
    {
        public long Id { get; private set; }
        public string Description { get; private set; }
        public long AssemblyId { get; private set; }
        public User SuggestedBy { get; private set; }

        public AssemblyTheme(long id, string description, long assemblyId, User suggestedBy)
        {
            Id = id;
            Description = description;
            AssemblyId = assemblyId;
            SuggestedBy = suggestedBy;
        }

        public AssemblyTheme(string description, long assemblyId, User suggestedBy)
        {
            Id = 0;
            Description = description;
            AssemblyId = assemblyId;
            SuggestedBy = suggestedBy;
        }
    }
}
