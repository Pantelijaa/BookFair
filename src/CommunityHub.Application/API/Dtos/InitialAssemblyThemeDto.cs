using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class InitialAssemblyThemeDto
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public long AssemblyId { get; set; }
    }
}
