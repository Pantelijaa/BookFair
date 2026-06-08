namespace CommunityHub.Application.Core.Domain
{
    public class CityObjectVote
    {
        public long Id { get; private set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long CityObjectId { get; private set; }
        public CityObject CityObject { get; set; }
        public DateTime VotedAt { get; private set; }

        public CityObjectVote(long id, long citizenId, long cityObjectId, DateTime votedAt)
        {
            Id = id;
            CitizenId = citizenId;
            CityObjectId = cityObjectId;
            VotedAt = votedAt;
        }

        public CityObjectVote(long citizenId, long cityObjectId)
        {
            Id = 0;
            CitizenId = citizenId;
            CityObjectId = cityObjectId;
            VotedAt = DateTime.UtcNow;
        }
    }
}