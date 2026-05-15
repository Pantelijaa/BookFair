namespace CommunityHub.Application.Core.Domain
{
    public class DistrictMeetingVote
{
    public long Id { get; private set; }
    public long CitizenId { get; private set; }
    public long MeetingId { get; private set; }
    public DateOnly PreferredDate { get; private set; }

    public DistrictMeetingVote(long citizenId, long meetingId, DateOnly preferredDate)
    {
        CitizenId = citizenId;
        MeetingId = meetingId;
        PreferredDate = preferredDate;
    }

    public void ChangePreference(DateOnly newDate)
    {
        PreferredDate = newDate;
    }
}
}

