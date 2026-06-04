using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class InitialAssemblyTheme : AssemblyTheme
    {
        public InitialAssemblyTheme(long id, string description) : base(id, description)
        {
        }

        public InitialAssemblyTheme(string description) : base(description)
        {
        }
    }
}
