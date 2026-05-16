namespace CommunityHub.Application.API.Dtos
{
    public class MeetingVotingResultDto
    {
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public long MeetingId { get; set; }
        public List<DateOnly> WinningDates { get; set; }
    }
}
