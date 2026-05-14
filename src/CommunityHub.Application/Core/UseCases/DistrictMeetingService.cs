using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMeetingService : IDistrictMeetingService
    {
        private readonly IDistrictMeetingRepository _districtMeetingRepo;
        private readonly IMapper _mapper;

        public DistrictMeetingService(IDistrictMeetingRepository districtMeetingRepo, IMapper mapper)
        {
            _districtMeetingRepo = districtMeetingRepo;
            _mapper = mapper;
        }
        public void CreateDistrictMeeting(DistrictMeetingDto districtMeetingDto)
        {
            DistrictMeeting districtMeeting = _mapper.Map<DistrictMeeting>(districtMeetingDto);
            _districtMeetingRepo.Insert(districtMeeting);
        }
        public void ScheduleDistrictMeeting(DistrictMeetingDto districtMeetingDto)
        {
            DistrictMeeting districtMeeting = _mapper.Map<DistrictMeeting>(districtMeetingDto);
            districtMeeting.ScheduleMeeting(districtMeetingDto.ScheduledDate.Value);
            _districtMeetingRepo.Update(districtMeeting);
        }
        public void CancelDistrictMeeting(DistrictMeetingDto districtMeetingDto)
        {
            DistrictMeeting districtMeeting = _mapper.Map<DistrictMeeting>(districtMeetingDto);
            districtMeeting.CancelMeeting();
            _districtMeetingRepo.Update(districtMeeting);
        }
        public List<DistrictMeetingDto> GetAllDistrictMeetingsForCoordinator(long coordinatorId)
        {
            List<DistrictMeeting> meetings = _districtMeetingRepo.GetByCoordinatorId(coordinatorId);
            return _mapper.Map<List<DistrictMeetingDto>>(meetings);
        }
        public List<DistrictMeetingDto> GetAllDistrictMeetingsForDistrict(long districtId)
        {
            List<DistrictMeeting> meetings = _districtMeetingRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<DistrictMeetingDto>>(meetings);
        }
        public DistrictMeetingDto? GetDistrictMeeting(long meetingId)
        {
            DistrictMeeting? meeting = _districtMeetingRepo.GetById(meetingId);
            if (meeting == null)
                return null;
            return _mapper.Map<DistrictMeetingDto>(meeting);
        }
    }

}
