namespace CommunityHub.Application.Core.Domain
{
    public enum SharedRoomRentType
    {
        OneDay,
        MultipleDays
    }

    public class SharedRoom
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public Floor Floor { get; private set; }
        public Building Building { get; private set; }
        public SharedRoomRentType RentType { get; private set; }
        public List<SharedRoomBooking> Bookings { get; private set; }

        public SharedRoom(long id, string name, string description, Floor floor, Building building, SharedRoomRentType rentType, List<SharedRoomBooking> bookings)
        {
            Id = id;
            Name = name;
            Description = description;
            Floor = floor;
            Building = building;
            RentType = rentType;
            Bookings = bookings;
        }

        public SharedRoom(string name, string description, Floor floor, Building building, SharedRoomRentType rentType)
        {
            Id = 0;
            Name = name;
            Description = description;
            Floor = floor;
            Building = building;
            RentType = rentType;
            Bookings = new();
        }

        public SharedRoom(long id,string name, string description, SharedRoomRentType rentType)
        {
            Id = id;
            Name = name;
            Description = description;
            Floor = null!;
            Building = null!;
            RentType = rentType;
            Bookings = new();
        }

        public void AddBooking(SharedRoomBooking booking)
        {
            if (Bookings == null)
            {
                Bookings = new List<SharedRoomBooking>();
            }

            Bookings.Add(booking);
        }

        public bool IsSingleDayRent()
        {
            return RentType == SharedRoomRentType.OneDay;
        }

        public bool IsMultipleDaysRent()
        {
            return RentType == SharedRoomRentType.MultipleDays;
        }

        public List<(DateOnly StartDate, DateOnly EndDate)> FindNextAvailableDates(DateOnly originalStart, DateOnly originalEnd)
        {
            int count = 2;
            int duration = originalEnd.DayNumber - originalStart.DayNumber;

            return Enumerable
                .Range(1, count * 365)
                .Select(offset => originalEnd.AddDays(offset))
                .Select(start => (StartDate: start, EndDate: start.AddDays(duration)))
                .Where(range => !Bookings.Any(b => b.StartDate == range.StartDate && b.EndDate == range.EndDate))
                .Take(count)
                .ToList();
        }

        public List<DateOnly> GetFreeDaysInRange(DateOnly startDate, DateOnly endDate)
        {
            var allDays = Enumerable.Range(0, endDate.DayNumber - startDate.DayNumber + 1).Select(offset => startDate.AddDays(offset)).ToList();
            var bookedDays = Bookings.Select(b => b.StartDate).ToList();
            return allDays.Except(bookedDays).ToList(); 
        }
    }
}
