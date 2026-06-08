using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ResidentMembershipDto
    {
        // Koristi se u 2.3 da stanaru prikaze listu zgrada čiji je clan kako bi odabrao u kojoj zgradi zeli otvoriti oglasnu tablu
        public long BuildingId { get; set; }
        public string BuildingAddress { get; set; } = string.Empty;   // npr. "Ulica 30"
        public int ApartmentNumber { get; set; }

        // Prikaz u ComboBox-u: "Ulica 30, stan 401"
        public string DisplayLabel => $"{BuildingAddress} – stan {ApartmentNumber}";

    }
}
