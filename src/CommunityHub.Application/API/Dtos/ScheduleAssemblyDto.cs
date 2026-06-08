using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ScheduleAssemblyDto
    {
        public long ManagerId { get; set; }
        public long BuildingId { get; set; }
        public DateTime ScheduledTime { get; set; }
        public List<string> Themes { get; set; }
        public string Status { get; set; }
    }
}
