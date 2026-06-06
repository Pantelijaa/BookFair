namespace CommunityHub.Application.Core.Domain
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
        public int TotalApartments { get; private set; }
        public List<BuildingImage> Images { get; private set; }
        public List<Assembly> Assemblies { get; private set; } = new List<Assembly>();


        //Koristi se prilikom citanja kompletne zgrade iz baze podataka(npr.od strane menadzera)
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

        //Koristi se prilikom kreiranja nove zgrade (jos uvijek nema ID, dodijelixe ga baza)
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

        //Koristi se prilikom citanja zgrada za rezultate pretrage
        public Building(long id, Address address, Neighborhood neighborhood, City city, int numberOfFloors, List<BuildingImage> pathToImages, int totalApartments)
        {
            Id = id;
            Manager = null!;
            Address = address;
            Neighborhood = neighborhood;
            City = city;
            NumberOfFloors = numberOfFloors;
            Floors = new List<Floor>();
            Images = pathToImages;
            TotalApartments = totalApartments;
        }

        public Building(long id, Address address)
        {
            Id = id;
            Address = address;
            Manager = null!;
            Neighborhood = null!;
            City = null!;
            NumberOfFloors = 0;
            TotalApartments = 0;
            Floors = new List<Floor>();
            Images = new List<BuildingImage>();

        }

        public void ScheduleAssembly(Assembly assembly)
        {
            Assemblies.Add(assembly);
        }

        public bool IsAssemblyDuplicate(Assembly assembly)
        {
            return Assemblies.Any(a => a.ScheduledTime == assembly.ScheduledTime && a.IsConfirmedOrScheduled());
        }

    }
}