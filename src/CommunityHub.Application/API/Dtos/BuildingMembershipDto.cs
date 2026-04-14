using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class BuildingMembershipDto
    {
        public int Id { get; set; }
        public string ResidentName { get; set; }
        public string ResidentSurname { get; set; }
        public int FloorNumber { get; set; }
        public int ApartmentNumber { get; set; }
        public DateOnly JoinDate { get; set; }
    }
}
