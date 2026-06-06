using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class SuggestedAssemblyTheme : AssemblyTheme
    {
        public long AssemblyId { get; private set; }
        public User SuggestedBy { get; private set; }
        public bool IsApproved { get; private set; }

        public SuggestedAssemblyTheme(long id, string description, long assemblyId, User suggestedBy, bool isApproved)
            : base(id, description)
        {
            AssemblyId = assemblyId;
            SuggestedBy = suggestedBy;
            IsApproved = isApproved;
        }

        public SuggestedAssemblyTheme(string description, long assemblyId, User suggestedBy, bool isApproved)
            : base(description)
        {
            AssemblyId = assemblyId;
            SuggestedBy = suggestedBy;
            IsApproved = isApproved;
        }

        public void Approve()
        {
            IsApproved = true;
        }
    }
}
