using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ReportProblemDto
    {
        public long ReporterUserId { get; set; }
        public long BuildingId { get; set; }
        public string Description { get; set; } = string.Empty;

        // Vrednosti: "Low" , "Medium" , "High"
        // UI prikazuje: "Može da čeka" , "Treba rešiti u narednom periodu" , "Potrebno hitno rešavanje"
        public string Priority { get; set; } = "Low";
    }
}
