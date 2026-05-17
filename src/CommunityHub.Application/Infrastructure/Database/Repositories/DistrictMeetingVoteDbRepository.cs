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
    }
}