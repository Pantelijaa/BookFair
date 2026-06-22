namespace CommunityHub.Application.API.Dtos
{
    public class EventDto
    {
        public long Id { get; set; }
        public long OrganizerCitizenId { get; set; }
        public string OrganizerName { get; set; }
        public long DistrictId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int MinVolunteers { get; set; }
        public int CurrentVolunteerCount { get; set; }
        public string Status { get; set; }
        public List<EventItemDto> RequiredItems { get; set; }
        public List<long> ApplicantCitizenIds { get; set; } = new();
    }

    public class EventItemDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsTaken { get; set; }
    }
}