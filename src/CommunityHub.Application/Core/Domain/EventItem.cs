namespace CommunityHub.Application.Core.Domain
{
    public class EventItem
    {
        public long Id { get; private set; }
        public long EventId { get; private set; }
        public string Name { get; private set; }
        public long? AssignedCitizenId { get; private set; }
        public EventItem(long eventId, string name)
        {
            EventId = eventId;
            Name = name;
            AssignedCitizenId = null;
        }
        public bool IsTaken() => AssignedCitizenId.HasValue;
        public void AssignToCitizen(long citizenId)
        {
            AssignedCitizenId = citizenId;
        }
    }
}
