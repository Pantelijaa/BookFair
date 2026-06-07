namespace CommunityHub.Application.Core.Domain
{
    public class CityObject
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public District District { get; set; }
        public int VoteCount { get; private set; }
        public DateOnly? LastVisitDate { get; private set; }

        public CityObject(long id, string name, string description, long districtId, string districtName, int voteCount = 0, DateOnly? lastVisitDate = null)
        {
            Id = id;
            Name = name;
            Description = description;
            District = new District(districtId, null!, districtName, null!, null!, null!, null!);
            VoteCount = voteCount;
            LastVisitDate = lastVisitDate;
        }

        public CityObject(string name, string description, long districtId, string districtName)
        {
            Id = 0;
            Name = name;
            Description = description;
            District = new District(districtId, null!, districtName, null!, null!, null!, null!);
            VoteCount = 0;
            LastVisitDate = null;
        }
        public CityObjectReservation Reserve(DateOnly reservationStartDate, DateOnly reservationEndDate)
        {
            return new CityObjectReservation(Id, Name, District.Id, District.Name, reservationStartDate, reservationEndDate);
        }

        public void UpdateVoteCount(int newCount)
        {
            VoteCount = newCount;
        }

        public void UpdateLastVisitDate(DateOnly visitDate)
        {
            if (LastVisitDate == null || visitDate > LastVisitDate.Value)
                LastVisitDate = visitDate;
        }
    }
}