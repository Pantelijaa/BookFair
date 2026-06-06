using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class ApartmentAssemblyResponseDto
    {
        public long Id { get; set; }
        public bool HasAccepted { get; set; }
        public long AssemblyId { get; set; }
        public long ApartmentId { get; set; }
        public long ApartmentNumber { get; set; }
    }
}
