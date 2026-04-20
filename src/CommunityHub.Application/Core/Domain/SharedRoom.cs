namespace CommunityHub.Application.Core.Domain
{
    public enum SharedRoomRentType
    {
        OneDay,
        MultipleDays
    }

    public class SharedRoom
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Floor Floor { get; set; }
        public Building Building { get; set; }
        public SharedRoomRentType RentType { get; set; }

        public SharedRoom(long id, string name, string description, Floor floor, Building building, SharedRoomRentType rentType)
        {
            Id = id;
            Name = name;
            Description = description;
            Floor = floor;
            Building = building;
            RentType = rentType;
        }

        public SharedRoom(string name, string description, Floor floor, Building building, SharedRoomRentType rentType)
        {
            Id = 0;
            Name = name;
            Description = description;
            Floor = floor;
            Building = building;
            RentType = rentType;
        }

    }
}
