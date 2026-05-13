namespace CommunityHub.Application.API.Dtos
{
    public class CreateEventDto
    {
        public long OrganizerCitizenId { get; set; }
        public long DistrictId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int MinVolunteers { get; set; }
        public List<string> RequiredItemNames { get; set; }
    }
}