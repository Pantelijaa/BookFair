namespace CommunityHub.Application.API.Dtos
{
    public class VolunteerAttendanceDto
    {
        public long CitizenId { get; set; }
        public string CitizenName { get; set; }
        public bool? WasPresent { get; set; }
    }

    public class RecordAttendanceDto
    {
        public long OrganizerCitizenId { get; set; }
        public long EventId { get; set; }
        public long VolunteerCitizenId { get; set; }
        public bool WasPresent { get; set; }
    }
}