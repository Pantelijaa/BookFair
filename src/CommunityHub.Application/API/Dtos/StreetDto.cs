using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class StreetDto
    {
        public string Name { get; set; }
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }
    }
}
