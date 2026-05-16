namespace CommunityHub.Application.Core.Domain
{
    public class EventApplication
    {
        public long Id { get; private set; }
        public long CitizenId { get; private set; }
        public long EventId { get; private set; }
        public List<long> SelectedItemIds { get; private set; }
        public bool? WasPresent { get; private set; }
    
    public EventApplication(long citizenId, long eventId, List<long> selectedItemIds)
        {
            CitizenId = citizenId;
            EventId = eventId;
            SelectedItemIds = selectedItemIds;
            WasPresent = null;
        }

        public void MarkAttendance(bool wasPresent)
        {
            WasPresent = wasPresent;
        }
    }
}
