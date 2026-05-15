namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictMeetingVoteRepository
    {
        long Insert(DistrictMeetingVote vote);
        DistrictMeetingVote? GetByCitizenAndMeeting(long citizenId, long meetingId);
        void Update(DistrictMeetingVote vote);
        List<MeetingVotingResult> GetVoteCountsCoordinatorMeetings(long coordinatorId);
        MeetingVotingResult GetVotingResultByMeetingId(long meetingId);
    }
}