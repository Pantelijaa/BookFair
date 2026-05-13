using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IMeetingVoteRepository
    {
        long Insert(MeetingVote vote);
        MeetingVote? GetByCitizenAndMeeting(long citizenId, long meetingId);
        void Update(MeetingVote vote);
    }
}