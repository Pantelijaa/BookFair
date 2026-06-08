using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class CreateAdvertisementDto
    {

        //prenosi podatke sa ui na servis pri kreiranju oglasa
        public long ResidentId { get; set; }
        public long BuildingId { get; set; }
        public string Description { get; set; } = string.Empty;

        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

    }
}
