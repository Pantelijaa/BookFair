using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IMeetingService
    {
        List<MeetingDto> GetByDistrict(long districtId);
        void CastVote(CastVoteDto dto);
        void ChangeVote(ChangeVoteDto dto);
    }
}