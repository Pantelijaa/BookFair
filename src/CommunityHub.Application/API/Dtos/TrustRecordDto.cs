namespace CommunityHub.Application.API.Dtos
{
    public class TrustRecordDto
    {
        public long CitizenId { get; set; }
        public string CitizenFirstName { get; set; }
        public string CitizenLastName { get; set; }
        public long OrganizedEventsCount { get; set; }
        public long VolunteeredEventsCount { get; set; }
        public DateTime MemberSince { get; set; }
        public string Level { get; set; }
    }
}