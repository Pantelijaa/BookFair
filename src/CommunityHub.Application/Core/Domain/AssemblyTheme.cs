using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public abstract class AssemblyTheme
    {
        public long Id { get; private set; }
        public string Description { get; private set; }
        public long AssemblyId { get; private set; }

        public AssemblyTheme(long id, string description, long assemblyId)
        {
            Id = id;
            Description = description;
            AssemblyId = assemblyId;
        }

        public AssemblyTheme(string description, long assemblyId)
        {
            Id = 0;
            Description = description;
            AssemblyId = assemblyId;
        }

        public AssemblyTheme(string description)
        {
            Id = 0;
            Description = description;
            AssemblyId = 0;
        }
    }
}
