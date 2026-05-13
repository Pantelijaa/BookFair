namespace CommunityHub.Application.API.Dtos
{
    public class MeetingDto
    {
        public long Id { get; set; }
        public long DistrictId { get; set; }
        public string Topic { get; set; }
        public TimeSpan HoldTime { get; set; }
        public DateTime DateRangeStart { get; set; }
        public DateTime DateRangeEnd { get; set; }
        public DateTime? FinalDate { get; set; }
        public string Status { get; set; }
    }

    public class CastVoteDto
    {
        public long CitizenId { get; set; }
        public long MeetingId { get; set; }
        public DateTime PreferredDate { get; set; }
    }

    public class ChangeVoteDto
    {
        public long CitizenId { get; set; }
        public long MeetingId { get; set; }
        public DateTime NewPreferredDate { get; set; }
    }
}