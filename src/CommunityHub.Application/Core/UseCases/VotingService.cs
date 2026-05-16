using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System;

namespace CommunityHub.Application.Core.UseCases
{
    public class VotingService : IVotingService
    {
        private readonly IDistrictMeetingRepository _meetingRepo;
        private readonly IDistrictMeetingVoteRepository _voteRepo;

        public VotingService(
            IDistrictMeetingRepository meetingRepo,
            IDistrictMeetingVoteRepository voteRepo)
        {
            _meetingRepo = meetingRepo;
            _voteRepo = voteRepo;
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
