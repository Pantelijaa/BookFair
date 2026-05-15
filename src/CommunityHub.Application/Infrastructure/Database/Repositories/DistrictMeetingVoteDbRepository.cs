using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMeetingVoteDbRepository : BaseDbRepository, IDistrictMeetingVoteRepository
    {
        public DistrictMeetingVoteDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(DistrictMeetingVote vote)
        {
            IDbCommand command = CreateCommand(@"
               INSERT INTO district_meeting_vote (citizen_id, meeting_id, preferred_date)
                VALUES (@citizenId, @meetingId, @preferredDate)
                RETURNING id");
            AddVoteParameters(command, vote);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public DistrictMeetingVote? GetByCitizenAndMeeting(long citizenId, long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, meeting_id, preferred_date
                FROM district_meeting_vote
                WHERE citizen_id = @citizenId AND meeting_id = @meetingId");
            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@meetingId", meetingId);
            return ReadSingle(command, MapVote);
        }

        public void Update(DistrictMeetingVote vote)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_meeting_vote
                SET preferred_date = @preferredDate
                WHERE citizen_id = @citizenId AND meeting_id = @meetingId");
            AddVoteParameters(command, vote);
            command.ExecuteNonQuery();
        }

        public List<MeetingVotingResult> GetVoteCountsCoordinatorMeetings(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dmv.meeting_id, dmv.preferred_date, COUNT(dmv.id) as vote_count, 
                       dm.date_range_start, dm.hold_time, d.id, d.name
                FROM district_meeting_vote dmv
                INNER JOIN district_meeting dm ON dmv.meeting_id = dm.id
                INNER JOIN district d ON dm.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId
                GROUP BY dmv.meeting_id, dmv.preferred_date, dm.date_range_start, dm.hold_time, d.id, d.name
                ORDER BY dmv.meeting_id, dmv.preferred_date");
            AddParameter(command, "@coordinatorId", coordinatorId);
            
            var voteRows = ReadList<VoteRowData>(command, MapReaderToEntity);
            var meetingVotes = BuildMeetingVotesDictionary(voteRows);
            return ConvertToMeetingVotingResults(meetingVotes);
        }

        public MeetingVotingResult GetVotingResultByMeetingId(long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dmv.meeting_id, dmv.preferred_date, COUNT(dmv.id) as vote_count, 
                       dm.date_range_start, dm.hold_time, d.id, d.name
                FROM district_meeting_vote dmv
                INNER JOIN district_meeting dm ON dmv.meeting_id = dm.id
                INNER JOIN district d ON dm.district_id = d.id
                WHERE dmv.meeting_id = @meetingId
                GROUP BY dmv.meeting_id, dmv.preferred_date, dm.date_range_start, dm.hold_time, d.id, d.name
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

            meetingVotes[voteRow.MeetingId].VotesByDate[voteRow.PreferredDate] = voteRow.VoteCount;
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

        private void AddVoteParameters(IDbCommand command, DistrictMeetingVote vote)
        {
            AddParameter(command, "@citizenId", vote.CitizenId);
            AddParameter(command, "@meetingId", vote.MeetingId);
            AddParameter(command, "@preferredDate", vote.PreferredDate);
        }

        private DistrictMeetingVote MapVote(IDataReader reader)
        {
            // Npgsql 10: DATE column → DateOnly
            var preferredDateRaw = reader["preferred_date"];
            DateOnly preferredDate = preferredDateRaw is DateOnly d
                ? d
                : DateOnly.FromDateTime(Convert.ToDateTime(preferredDateRaw));

            var vote = new DistrictMeetingVote(
                Convert.ToInt64(reader["citizen_id"]),
                Convert.ToInt64(reader["meeting_id"]),
                preferredDate
            );
            typeof(DistrictMeetingVote).GetProperty("Id")!.SetValue(vote, Convert.ToInt64(reader["id"]));
            return vote;
        }

        private VoteRowData MapReaderToEntity(IDataReader reader)
        {
            long meetingId = reader.GetInt64(0);
            DateOnly preferredDate = DateOnly.FromDateTime(reader.GetDateTime(1));
            long voteCount = reader.GetInt64(2);
            
            DateOnly dateRangeStart = DateOnly.FromDateTime(reader.GetDateTime(3));
            TimeOnly holdTime = TimeOnly.FromTimeSpan((TimeSpan)reader.GetValue(4));
            DateTime startDateTime = dateRangeStart.ToDateTime(holdTime);
            
            long districtId = reader.GetInt64(5);
            string districtName = reader.GetString(6);
            
            return new VoteRowData(meetingId, preferredDate, voteCount, startDateTime, districtId, districtName);
        }

        private record VoteRowData(long MeetingId, DateOnly PreferredDate, long VoteCount, DateTime StartDateTime, long DistrictId, string DistrictName);
    }
}