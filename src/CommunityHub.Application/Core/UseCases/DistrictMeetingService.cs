using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMeetingService : IDistrictMeetingService
    {
        private readonly IDistrictMeetingRepository _meetingRepo;
        private readonly IMeetingVotingResultRepository _votingResultRepo;
        private readonly IMapper _mapper;

        public DistrictMeetingService(
            IDistrictMeetingRepository meetingRepo,
            IMeetingVotingResultRepository votingResultRepo,
            IMapper mapper)
        {
            _meetingRepo = meetingRepo;
            _votingResultRepo = votingResultRepo;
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

        // --- Voting result methods ---

        [Transactional]
        public void FinalizeMeetingDate(DistrictMeetingDto dto)
        {
            DistrictMeeting meeting = GetExistingMeeting(dto.Id);
            meeting.ScheduleMeeting(dto.ScheduledDate);
            _meetingRepo.Update(meeting);
        }

        public List<MeetingVotingResultDto> GetNoVotes(long coordinatorId)
        {
            var results = _votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId);
            return results
                .Where(r => r.IsWithin24Hours() && !r.HasVotes())
                .Select(MapToDto)
                .ToList();
        }

        public List<MeetingVotingResultDto> GetWinnerVotes(long coordinatorId)
        {
            var results = _votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId);
            return results
                .Where(r => r.IsWithin24Hours() && r.HasVotes() && r.GetMostVotedDate().Count == 1)
                .Select(r =>
                {
                    r.SetWinningDate(r.GetMostVotedDate().FirstOrDefault());
                    return MapToDto(r);
                })
                .ToList();
        }

        public List<MeetingVotingResultDto> GetTiedVotes(long coordinatorId)
        {
            var results = _votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId);
            return results
                .Where(r => r.IsWithin24Hours() && r.HasVotes() && r.GetMostVotedDate().Count > 1)
                .Select(r =>
                {
                    r.SetWinningDate(null);
                    return MapToDto(r);
                })
                .ToList();
        }

        // --- Helpers ---

        private DistrictMeeting GetExistingMeeting(long meetingId)
        {
            return _meetingRepo.GetById(meetingId)
                ?? throw new InvalidOperationException("Sastanak nije pronađen.");
        }

        private static MeetingVotingResultDto MapToDto(MeetingVotingResult r) =>
            new MeetingVotingResultDto
            {
                DistrictId = r.DistrictId,
                DistrictName = r.DistrictName,
                MeetingId = r.MeetingId,
                WinningDates = r.GetMostVotedDate()
            };
    }
}
