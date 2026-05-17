using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IMeetingVotingResultRepository
    {
        List<MeetingVotingResult> GetVoteCountsCoordinatorMeetings(long coordinatorId);
        MeetingVotingResult GetVotingResultByMeetingId(long meetingId);
    }
}
