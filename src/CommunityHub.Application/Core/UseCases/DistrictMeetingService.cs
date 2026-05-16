using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMeetingService : IDistrictMeetingService
    {
        private readonly IDistrictMeetingRepository _meetingRepo;
        private readonly IMapper _mapper;

        public DistrictMeetingService(
            IDistrictMeetingRepository meetingRepo,
            IMapper mapper)
        {
            _meetingRepo = meetingRepo;
            _mapper = mapper;
        }

        // --- Coordinator use cases (3.3) ---

        public void CreateDistrictMeeting(DistrictMeetingDto dto)
        {
            DistrictMeeting meeting = _mapper.Map<DistrictMeeting>(dto);
            meeting.District = new District(dto.DistrictId, null, string.Empty, string.Empty, null, null, new List<DistrictImage>());
            _meetingRepo.Insert(meeting);
        }

        [Transactional]
        public void ScheduleDistrictMeeting(DistrictMeetingDto dto)
        {
            DistrictMeeting meeting = GetExistingMeeting(dto.Id);
            meeting.ScheduleMeeting(dto.ScheduledDate!.Value);
            _meetingRepo.Update(meeting);
        }

        [Transactional]
        public void CancelDistrictMeeting(DistrictMeetingDto dto)
        {
            DistrictMeeting meeting = GetExistingMeeting(dto.Id);
            meeting.CancelMeeting();
            _meetingRepo.Update(meeting);
        }

        public List<DistrictMeetingDto> GetAllMeetingsForCoordinator(long coordinatorId)
        {
            List<DistrictMeeting> meetings = _meetingRepo.GetByCoordinatorId(coordinatorId);
            return _mapper.Map<List<DistrictMeetingDto>>(meetings);
        }

        // --- Citizen use cases (4.5) ---

        public List<DistrictMeetingDto> GetAllMeetingsForDistrict(long districtId)
        {
            List<DistrictMeeting> meetings = _meetingRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<DistrictMeetingDto>>(meetings);
        }

        public DistrictMeetingDto? GetMeeting(long meetingId)
        {
            DistrictMeeting? meeting = _meetingRepo.GetById(meetingId);
            return meeting == null ? null : _mapper.Map<DistrictMeetingDto>(meeting);
        }

        private DistrictMeeting GetExistingMeeting(long meetingId)
        {
            return _meetingRepo.GetById(meetingId)
                ?? throw new InvalidOperationException("Sastanak nije pronađen.");
        }
    }
}
