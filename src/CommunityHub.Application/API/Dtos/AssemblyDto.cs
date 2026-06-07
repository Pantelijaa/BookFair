using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    // Koristi se za prikaz skupštine stanaru (2.8)
    public class AssemblyDto
    {
        public long Id { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string HeldAtAddress { get; set; }   = string.Empty;
        public int TotalApartments { get; set; }
        public List<InitialAssemblyThemeDto> InitalThemes { get; set; } 
        public List<SuggestedAssemblyThemeDto> SuggestedThemes { get; set; }
        public List<ApartmentAssemblyResponseDto> ApartmentResponses { get; set; }
    }
}