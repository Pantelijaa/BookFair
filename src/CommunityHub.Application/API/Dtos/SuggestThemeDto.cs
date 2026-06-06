using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    // Predlaganje teme (2.8)
    public class SuggestThemeDto
    {
        public long AssemblyId { get; set; }
        public long UserId { get; set; }
        public long BuildingId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
