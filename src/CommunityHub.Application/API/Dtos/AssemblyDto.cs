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
        public List<string> InitialThemes { get; set; } = new();
        public List<SuggestedThemeDto> SuggestedThemes { get; set; } = new();

        // Da li je ovaj stan prijavio prisustvo
        public bool MyApartmentHasResponded { get; set; }
        public bool MyApartmentAccepted { get; set; }

        // Koliko % stanova je potvrdilo (informativno)
        public int TotalApartments { get; set; }
        public int AcceptedCount { get; set; }

        public bool IsWithin24Hours =>
            (ScheduledTime - DateTime.Now).TotalHours <= 24 && ScheduledTime > DateTime.Now;

        public bool CanRegisterOrCancel =>
            (Status == "Scheduled" || Status == "Confirmed") && ScheduledTime > DateTime.Now;
    }

    public class SuggestedThemeDto
    {
        public long Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SuggestedByName { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }

    // Prijava/otkazivanje prisustva (2.8)
    public class RegisterAttendanceDto
    {
        public long AssemblyId { get; set; }
        public long UserId { get; set; }       // stanar
        public long BuildingId { get; set; }   // koja zgrada (za proveru članstva)
        public bool IsAttending { get; set; }  // true = prijava, false = otkaz
    }

    // Predlaganje teme (2.8)
    public class SuggestThemeDto
    {
        public long AssemblyId { get; set; }
        public long UserId { get; set; }
        public long BuildingId { get; set; }  
        public string Description { get; set; } = string.Empty;
    }
}