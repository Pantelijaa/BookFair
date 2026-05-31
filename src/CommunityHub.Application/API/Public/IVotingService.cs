using CommunityHub.Application.API.Dtos;
using System;

namespace CommunityHub.Application.API.Public
{
    public interface IVotingService
    {
        void CastVote(CastVoteDto dto);
        void ChangeVote(ChangeVoteDto dto);
        DateOnly? GetExistingVote(long citizenId, long meetingId);
    }
}