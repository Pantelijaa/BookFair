using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace CommunityHub.Application.Domain
{
    public class Building
    {
        public long Id { get; private set; }
        public User Manager { get; private set; }
        public Address Address { get; private set; }
        public Neighborhood Neighborhood { get; private set; }
        public City City { get; private set; } // Location => City already has a reference to Country
        public int NumberOfFloors { get; private set; }
        public List<Floor> Floors { get; private set; }
        public List<BuildingImage> Images { get; private set; }

        public Building(long id, User manager, Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<Floor> floors, List<BuildingImage> pathToImages)
        {
            Id = id;
            Manager = manager;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            Floors = floors;
            Images = pathToImages;
        }

        public Building(Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<Floor> floors, List<BuildingImage> pathToImages)
        {
            Id = 0;
            Manager = null!;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            Floors = floors;
            Images = pathToImages;
        }

    }
}
