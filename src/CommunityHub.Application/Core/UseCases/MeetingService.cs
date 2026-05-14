using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class MeetingService : IMeetingService
    {
        private readonly IMeetingRepository _meetingRepo;
        private readonly IMeetingVoteRepository _voteRepo;
        private readonly IMapper _mapper;

        public MeetingService(
            IMeetingRepository meetingRepo,
            IMeetingVoteRepository voteRepo,
            IMapper mapper)
        {
            _meetingRepo = meetingRepo;
            _voteRepo = voteRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Vraća sve sastanke datog kvarta.
        /// </summary>
        public List<MeetingDto> GetByDistrict(long districtId)
        {
            var meetings = _meetingRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<MeetingDto>>(meetings);
        }

        /// <summary>
        /// Beleži glas građanina za preferirani datum sastanka.
        /// Glasanje je moguće najkasnije 24h pre početka opsega datuma.
        /// </summary>
        [Transactional]
        public void CastVote(CastVoteDto dto)
        {
            var meeting = _meetingRepo.GetById(dto.MeetingId)
                ?? throw new InvalidOperationException("Sastanak nije pronađen.");

            ValidateVotingDeadline(meeting);
            ValidatePreferredDateIsInRange(dto.PreferredDate, meeting);

            bool alreadyVoted = _voteRepo.GetByCitizenAndMeeting(dto.CitizenId, dto.MeetingId) != null;
            if (alreadyVoted)
                throw new InvalidOperationException("Već ste glasali za ovaj sastanak. Koristite izmenu glasa.");

            var vote = new MeetingVote(dto.CitizenId, dto.MeetingId, dto.PreferredDate);
            _voteRepo.Insert(vote);
        }

        /// <summary>
        /// Menja prethodni glas građanina za novi preferirani datum.
        /// Izmena je moguća najkasnije 24h pre početka opsega datuma.
        /// </summary>
        [Transactional]
        public void ChangeVote(ChangeVoteDto dto)
        {
            var meeting = _meetingRepo.GetById(dto.MeetingId)
                ?? throw new InvalidOperationException("Sastanak nije pronađen.");

            ValidateVotingDeadline(meeting);
            ValidatePreferredDateIsInRange(dto.NewPreferredDate, meeting);

            var existingVote = _voteRepo.GetByCitizenAndMeeting(dto.CitizenId, dto.MeetingId)
                ?? throw new InvalidOperationException("Nije pronađen postojeći glas koji bi se izmenio.");

            existingVote.ChangePreference(dto.NewPreferredDate);
            _voteRepo.Update(existingVote);
        }

        private void ValidateVotingDeadline(Meeting meeting)
        {
            bool deadlinePassed = (meeting.DateRangeStart - DateTime.Now).TotalHours < 24;
            if (deadlinePassed)
                throw new InvalidOperationException(
                    "Glasanje nije moguće manje od 24h pre početka opsega datuma.");
        }

        private void ValidatePreferredDateIsInRange(DateTime preferredDate, Meeting meeting)
        {
            bool isInRange = preferredDate >= meeting.DateRangeStart
                             && preferredDate <= meeting.DateRangeEnd;
            if (!isInRange)
                throw new ArgumentException(
                    "Odabrani datum mora biti unutar opsega datuma sastanka.");
        }
    }
}