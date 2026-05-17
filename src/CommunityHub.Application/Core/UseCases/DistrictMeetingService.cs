using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Linq;

namespace CommunityHub.Application.Core.UseCases
{
    public class DistrictMeetingService : IDistrictMeetingService
    {
        private readonly IDistrictMeetingRepository _meetingRepo;
        private readonly IDistrictMeetingVoteRepository _voteRepo;
        private readonly IMeetingVotingResultRepository _votingResultRepo;
        private readonly IMapper _mapper;

        public DistrictMeetingService(
            IDistrictMeetingRepository meetingRepo,
            IDistrictMeetingVoteRepository voteRepo,
            IMeetingVotingResultRepository votingResultRepo,
            IMapper mapper)
        {
            _meetingRepo = meetingRepo;
            _voteRepo = voteRepo;
            _votingResultRepo = votingResultRepo;
            _mapper = mapper;
        }

        // --- Coordinator use cases (3.3) ---

        public void CreateDistrictMeeting(DistrictMeetingDto dto)
        {
            DistrictMeeting meeting = _mapper.Map<DistrictMeeting>(dto);
            // District is ignored by the mapper; inject a stub with only the ID needed for persistence
            meeting.District = new District(dto.DistrictId, null, string.Empty, string.Empty, null, null, new List<DistrictImage>());
            _meetingRepo.Insert(meeting);
        }
        public List<MeetingVotingResultDto> GetNoVotes(long coordinatorId)
        {
            return _mapper.Map<List<MeetingVotingResultDto>>(_votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId).Where(m => m.IsWithin24Hours() && m.GetMostVotedDate().Count == 0).ToList());
        }
        public List<MeetingVotingResultDto> GetWinnerVotes(long coordinatorId)
        {
            return _mapper.Map<List<MeetingVotingResultDto>>(_votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId).Where(m => m.IsWithin24Hours() && m.GetMostVotedDate().Count == 1).ToList());
        }

        public List<MeetingVotingResultDto> GetTiedVotes(long coordinatorId)
        {
            return _mapper.Map<List<MeetingVotingResultDto>>(_votingResultRepo.GetVoteCountsCoordinatorMeetings(coordinatorId).Where(m => m.IsWithin24Hours() && m.GetMostVotedDate().Count > 1).ToList());
        }
        public void FinalizeMeetingDate(DistrictMeetingDto dto)
        {
            var meetingVotingResult = _votingResultRepo.GetVotingResultByMeetingId(dto.Id);
            meetingVotingResult.SetWinningDate(dto.ScheduledDate);
            var meeting = GetExistingMeeting(dto.Id);
            meeting.ScheduleMeeting(meetingVotingResult.WinningDate);
            _meetingRepo.Update(meeting);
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

        /// <summary>
        /// Citizen casts a vote for a preferred date within the meeting range.
        /// Allowed only if more than 24h remain before the range start.
        /// </summary>
        [Transactional]
        public void CastVote(CastVoteDto dto)
        {
            DistrictMeeting meeting = GetExistingMeeting(dto.MeetingId);
            EnsureVotingOpen(meeting);
            EnsureDateInRange(dto.PreferredDate, meeting);
            EnsureNotAlreadyVoted(dto.CitizenId, dto.MeetingId);

            _voteRepo.Insert(new DistrictMeetingVote(dto.CitizenId, dto.MeetingId, dto.PreferredDate));
        }

        /// <summary>
        /// Citizen changes a previously cast vote to a new preferred date.
        /// Allowed only if more than 24h remain before the range start.
        /// </summary>
        [Transactional]
        public void ChangeVote(ChangeVoteDto dto)
        {
            DistrictMeeting meeting = GetExistingMeeting(dto.MeetingId);
            EnsureVotingOpen(meeting);
            EnsureDateInRange(dto.NewPreferredDate, meeting);

            DistrictMeetingVote vote = GetExistingVote(dto.CitizenId, dto.MeetingId);
            vote.ChangePreference(dto.NewPreferredDate);
            _voteRepo.Update(vote);
        }

        // --- Private helpers ---

        private DistrictMeeting GetExistingMeeting(long meetingId)
        {
            return _meetingRepo.GetById(meetingId)
                ?? throw new InvalidOperationException("Sastanak nije pronađen.");
        }

        private DistrictMeetingVote GetExistingVote(long citizenId, long meetingId)
        {
            return _voteRepo.GetByCitizenAndMeeting(citizenId, meetingId)
                ?? throw new InvalidOperationException("Nije pronađen postojeći glas koji bi se izmenio.");
        }

        private static void EnsureVotingOpen(DistrictMeeting meeting)
        {
            if (meeting.Status != MeetingStatus.Preparation)
                throw new InvalidOperationException(
                    "Glasanje je moguće samo za sastanke koji su u pripremi.");

            if (meeting.IsVotingDeadlineReached())
                throw new InvalidOperationException(
                    "Glasanje nije moguće manje od 24h pre početka opsega datuma.");
        }

        private static void EnsureDateInRange(DateOnly date, DistrictMeeting meeting)
        {
            if (date < meeting.DateRangeStart || date > meeting.DateRangeEnd)
                throw new ArgumentException(
                    "Odabrani datum mora biti unutar opsega datuma sastanka.");
        }

        private void EnsureNotAlreadyVoted(long citizenId, long meetingId)
        {
            if (_voteRepo.GetByCitizenAndMeeting(citizenId, meetingId) != null)
                throw new InvalidOperationException(
                    "Već ste glasali za ovaj sastanak. Koristite izmenu glasa.");
        }
    }
}