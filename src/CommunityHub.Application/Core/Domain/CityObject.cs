namespace CommunityHub.Application.Core.Domain
{
    public class CityObject
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public int VoteCount { get; private set; }
        public DateOnly? LastVisitDate { get; private set; }

        public CityObject(long id, string name, string description, long districtId, int voteCount = 0, DateOnly? lastVisitDate = null)
        {
            Id = id;
            Name = name;
            Description = description;
            DistrictId = districtId;
            VoteCount = voteCount;
            LastVisitDate = lastVisitDate;
        }

        public CityObject(string name, string description, long districtId)
        {
            Id = 0;
            Name = name;
            Description = description;
            DistrictId = districtId;
            VoteCount = 0;
            LastVisitDate = null;
        }

        public void UpdateVoteCount(int newCount)
        {
            VoteCount = newCount;
        }

        public void UpdateLastVisitDate(DateOnly visitDate)
        {
            LastVisitDate = visitDate;
        }
    }
}