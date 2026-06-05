using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class AnonymousReveiwDto
    {
        public long Id { get; set; }
        public long DistrictId { get; set; }
        public int Rating { get; set; }
        public string? Explanation { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ReportCount { get; set; }
        public bool IsRemoved { get; set; }
    }
}
