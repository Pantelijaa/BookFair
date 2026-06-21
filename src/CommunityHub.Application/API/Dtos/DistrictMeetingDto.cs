namespace CommunityHub.Application.API.Dtos
{
    public class DistrictMeetingDto
    {
        public long Id { get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Subject { get; set; }
        public string SubjectSrpski => Subject switch
        {
            "MotivatingInactiveCitizens" => "Motivisanje neaktivnih gradjanina",
            "WelcomingNewCitizens" => "Dobrodošlica",
            _ => Subject
        };
        public TimeOnly MeetingTime { get; set; }
        public string Status { get; set; }
        public string StatusSrpski => Status switch
        {
            "Scheduled" => "Zakazano",
            "Preparation" => "Priprema",
            "Canceled" => "Otkazano",
            _ => Status
        };
        public DateOnly DateRangeStart { get; set; }
        public DateOnly DateRangeEnd { get; set; }
        public DateOnly? ScheduledDate { get; set; }
        public string DisplayDate { get; set; }
        public bool IsVotingDeadlinePassed { get; set; }
    }

    public class CastVoteDto
    {
        public long CitizenId { get; set; }
        public long MeetingId { get; set; }
        public DateOnly PreferredDate { get; set; }
    }

    public class ChangeVoteDto
    {
        public long CitizenId { get; set; }
        public long MeetingId { get; set; }
        public DateOnly NewPreferredDate { get; set; }
    }
}