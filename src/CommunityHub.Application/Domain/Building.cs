using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace CommunityHub.Application.Domain
{
    public class Building
    {
        public long Id { get; private set; }
        public Address Address { get; private set; }
        public Neighborhood Neighborhood { get; private set; }
        public City City { get; private set; } // Location => City already has a reference to Country
        public int NumberOfFloors { get; private set; }
        public List<List<int>> FloorFlats { get; private set; } // e.g. [[101, 102], [201, 202, 203], [301]] for a building with 3 floors and varying number of flats
        public List<string> PathToImages { get; private set; }

        public Building(long id, Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<List<int>> floorFlats, List<string> pathToImages)
        {
            Id = id;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            FloorFlats = floorFlats;
            PathToImages = pathToImages;
        }

        public Building(Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<List<int>> floorFlats, List<string> pathToImages)
        {
            Id = 0;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            FloorFlats = floorFlats;
            PathToImages = pathToImages;
        }
    }
}
