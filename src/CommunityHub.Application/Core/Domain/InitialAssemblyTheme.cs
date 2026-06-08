using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class InitialAssemblyTheme : AssemblyTheme
    {
        public InitialAssemblyTheme(long id, string description, long assemblyId) : base(id, description, assemblyId)
        {
        }

        public InitialAssemblyTheme(string description, long assemblyId) : base(description, assemblyId)
        {
        }

        public InitialAssemblyTheme(string description) : base(description)
        {
        }
    }
}
