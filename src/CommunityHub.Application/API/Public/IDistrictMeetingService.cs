using CommunityHub.Application.API.Dtos;


namespace CommunityHub.Application.API.Public
{
    public interface IDistrictMeetingService
    {
        void CreateDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        void ScheduleDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        void CancelDistrictMeeting(DistrictMeetingDto districtMeetingDto);
        List<DistrictMeetingDto> GetAllDistrictMeetingsForCoordinator(long coordinatorId);
        List<DistrictMeetingDto> GetAllDistrictMeetingsForDistrict(long districtId);
        DistrictMeetingDto? GetDistrictMeeting(long districtId);

    }
}
