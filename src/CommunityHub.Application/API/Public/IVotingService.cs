using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IVotingService
    {
        void CastVote(CastVoteDto dto);
        void ChangeVote(ChangeVoteDto dto);
    }
}
