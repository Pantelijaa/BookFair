using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class TimeSlotDto
    {
        //prenosi slobodne termine na ui
        public long Id { get; set; }
        public long AdvertisementId { get; set; }

        public string Date { get; set; } = string.Empty;
        public string StartTime {  get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}
