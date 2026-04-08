using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Domain
{
    public class BuildingMembership
    {
        public long Id { get; private set; }
        public long ResidentId { get; private set; }
        public long BuildingId { get; private set; }
        public int FloorNumber { get; private set; }
        public int ApartmentNumber { get; private set; }
        public DateTime JoinDate { get; private set; }

        // Konstruktor za čitanje iz baze (sa id-em)
        public BuildingMembership(long id, long residentId, long buildingId, int floorNumber, int apartmentNumber, DateTime joinDate)
        {
            Id = id;
            ResidentId = residentId;
            BuildingId = buildingId;
            FloorNumber = floorNumber;
            ApartmentNumber = apartmentNumber;
            JoinDate = joinDate;
        }

        // Konstruktor za kreiranje novog članstva
        public BuildingMembership(long residentId, long buildingId, int floorNumber, int apartmentNumber)
        {
            Id = 0;
            ResidentId = residentId;
            BuildingId = buildingId;
            FloorNumber = floorNumber;
            ApartmentNumber = apartmentNumber;
            JoinDate = DateTime.Now;
        }
    }
}
