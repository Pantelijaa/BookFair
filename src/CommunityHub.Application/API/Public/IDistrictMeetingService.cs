using CommunityHub.Application.API.Dtos;
using System.Collections.Generic;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictMeetingService
    {
        void CreateDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        void ScheduleDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        void CancelDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        List<DistrictMeetingDto> GetAllMeetingsForCoordinator(long coordinatorId);
        List<DistrictMeetingDto> GetAllMeetingsForDistrict(long districtId);
        DistrictMeetingDto? GetMeeting(long meetingId);
        void FinalizeMeetingDate(DistrictMeetingDto districtMeetingDto);
        List<MeetingVotingResultDto> GetNoVotes(long coordinatorId);
        List<MeetingVotingResultDto> GetWinnerVotes(long coordinatorId);
        List<MeetingVotingResultDto> GetTiedVotes(long coordinatorId);
    }
}