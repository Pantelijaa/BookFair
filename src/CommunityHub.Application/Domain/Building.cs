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
        public List<Image> PathToImages { get; private set; }

        public Building(long id, User manager, Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<Floor> floors, List<Image> pathToImages)
        {
            Id = id;
            Manager = manager;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            Floors = floors;
            PathToImages = pathToImages;
        }

        public Building(User manager, Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<Floor> floors, List<Image> pathToImages)
        {
            Id = 0;
            Manager = manager;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            Floors = floors;
            PathToImages = pathToImages;
        }
    }
}
