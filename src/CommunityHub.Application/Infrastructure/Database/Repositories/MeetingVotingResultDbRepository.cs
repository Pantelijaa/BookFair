using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class MeetingVotingResultDbRepository : BaseDbRepository, IMeetingVotingResultRepository
    {
        public MeetingVotingResultDbRepository(IDbSession dbSession) : base(dbSession) { }

        public List<MeetingVotingResult> GetVoteCountsCoordinatorMeetings(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dm.id, dmv.preferred_date, COUNT(dmv.id) as vote_count, 
                       dm.date_range_start, dm.hold_time, d.id, d.name
                FROM district_meeting_vote dmv
                RIGHT JOIN district_meeting dm ON dmv.meeting_id = dm.id
                INNER JOIN district d ON dm.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId AND dm.status = 'Preparation'
                GROUP BY dm.id, dmv.preferred_date, dm.date_range_start, dm.hold_time, d.id, d.name
                ORDER BY dm.id, dmv.preferred_date");
            AddParameter(command, "@coordinatorId", coordinatorId);
            
            var voteRows = ReadList<VoteRowData>(command, MapReaderToEntity);
            var meetingVotes = BuildMeetingVotesDictionary(voteRows);
            return ConvertToMeetingVotingResults(meetingVotes);
        }

        public MeetingVotingResult GetVotingResultByMeetingId(long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dm.id, dmv.preferred_date, COUNT(dmv.id) as vote_count, 
                       dm.date_range_start, dm.hold_time, d.id, d.name
                FROM district_meeting dm
                INNER JOIN district d ON dm.district_id = d.id
                LEFT JOIN district_meeting_vote dmv ON dmv.meeting_id = dm.id
                WHERE dm.id = @meetingId
                GROUP BY dm.id, dmv.preferred_date, dm.date_range_start, dm.hold_time, d.id, d.name
                ORDER BY dmv.preferred_date");
            AddParameter(command, "@meetingId", meetingId);

            var voteRows = ReadList<VoteRowData>(command, MapReaderToEntity);
            var meetingVotes = BuildMeetingVotesDictionary(voteRows);
            return ConvertToMeetingVotingResults(meetingVotes).FirstOrDefault()!;
        }

        private void BuildMeetingVoteDictionary(
            Dictionary<long, (DateTime StartDateTime, long DistrictId, string DistrictName, Dictionary<DateOnly, long> VotesByDate)> meetingVotes,
            VoteRowData voteRow)
        {
            if (!meetingVotes.ContainsKey(voteRow.MeetingId))
            {
                meetingVotes[voteRow.MeetingId] = (voteRow.StartDateTime, voteRow.DistrictId, voteRow.DistrictName, new Dictionary<DateOnly, long>());
            }

            // Only add to dictionary if preferredDate is not null (meetings with votes)
            if (voteRow.PreferredDate.HasValue)
            {
                meetingVotes[voteRow.MeetingId].VotesByDate[voteRow.PreferredDate.Value] = voteRow.VoteCount;
            }
        }

        private Dictionary<long, (DateTime StartDateTime, long DistrictId, string DistrictName, Dictionary<DateOnly, long> VotesByDate)> BuildMeetingVotesDictionary(
            List<VoteRowData> voteRows)
        {
            var meetingVotes = new Dictionary<long, (DateTime StartDateTime, long DistrictId, string DistrictName, Dictionary<DateOnly, long> VotesByDate)>();
            
            foreach (var row in voteRows)
            {
               BuildMeetingVoteDictionary(meetingVotes, row);
            }
            
            return meetingVotes;
        }

        private List<MeetingVotingResult> ConvertToMeetingVotingResults(
            Dictionary<long, (DateTime StartDateTime, long DistrictId, string DistrictName, Dictionary<DateOnly, long> VotesByDate)> meetingVotes)
        {
            return meetingVotes.Select(kvp => 
                new MeetingVotingResult(kvp.Value.DistrictId, kvp.Value.DistrictName, kvp.Key, kvp.Value.StartDateTime, kvp.Value.VotesByDate)
            ).ToList();
        }

        private VoteRowData MapReaderToEntity(IDataReader reader)
        {
            long meetingId = reader.GetInt64(0);
            DateOnly? preferredDate = reader.IsDBNull(1) ? null : DateOnly.FromDateTime(reader.GetDateTime(1));
            long voteCount = reader.GetInt64(2);
            
            DateOnly dateRangeStart = DateOnly.FromDateTime(reader.GetDateTime(3));
            TimeOnly holdTime = (TimeOnly)reader.GetValue(4);
            DateTime startDateTime = dateRangeStart.ToDateTime(holdTime);
            
            long districtId = reader.GetInt64(5);
            string districtName = reader.GetString(6);
            
            return new VoteRowData(meetingId, preferredDate, voteCount, startDateTime, districtId, districtName);
        }

        private record VoteRowData(long MeetingId, DateOnly? PreferredDate, long VoteCount, DateTime StartDateTime, long DistrictId, string DistrictName);
    }
}
