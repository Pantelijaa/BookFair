using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class BuildingMembership
    {
        public long Id { get; private set; }
        public User Resident { get; private set; }
        public Building Building { get; private set; }
        public int FloorNumber { get; private set; }
        public int ApartmentNumber { get; private set; }
        public DateOnly JoinDate { get; private set; }

        // Konstruktor za čitanje iz baze (sa id-em)
        public BuildingMembership(long id, User resident, Building building, int floorNumber, int apartmentNumber, DateOnly joinDate)
        {
            Id = id;
            Resident = resident;
            Building = building;
            FloorNumber = floorNumber;
            ApartmentNumber = apartmentNumber;
            JoinDate = joinDate;
        }

        // Konstruktor za kreiranje novog članstva
        public BuildingMembership(User resident, Building building, int floorNumber, int apartmentNumber)
        {
            Id = 0;
            Resident = resident;
            Building = building;
            FloorNumber = floorNumber;
            ApartmentNumber = apartmentNumber;
            JoinDate = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}
