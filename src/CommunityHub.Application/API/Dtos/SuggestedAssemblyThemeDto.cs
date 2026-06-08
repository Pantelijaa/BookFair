using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class SuggestedAssemblyThemeDto
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public long AssemblyId { get; set; }
        public long SuggestorId { get; set; }
        public string SuggestedByName { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }
}
