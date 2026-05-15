using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IEventService
    {
        long Create(CreateEventDto dto);
        List<EventDto> GetByDistrict(long districtId);
        void RefreshStatuses(long districtId);
        void SubmitApplication(SubmitApplicationDto dto);
        List<VolunteerAttendanceDto> GetVolunteers(long eventId);
        void RecordAttendance(RecordAttendanceDto dto);
    }
}