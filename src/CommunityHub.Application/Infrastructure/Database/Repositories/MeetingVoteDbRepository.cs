using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class MeetingVoteDbRepository : BaseDbRepository, IMeetingVoteRepository
    {
        public MeetingVoteDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Čuva novi glas građanina za datum sastanka.
        /// </summary>
        public long Insert(MeetingVote vote)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_meeting_vote (citizen_id, meeting_id, preferred_date)
                VALUES (@citizenId, @meetingId, @preferredDate)
                RETURNING id");

            AddParameter(command, "@citizenId", vote.CitizenId);
            AddParameter(command, "@meetingId", vote.MeetingId);
            AddParameter(command, "@preferredDate", vote.PreferredDate);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        /// <summary>
        /// Vraća glas određenog građanina za određeni sastanak.
        /// </summary>
        public MeetingVote? GetByCitizenAndMeeting(long citizenId, long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, meeting_id, preferred_date
                FROM district_meeting_vote
                WHERE citizen_id = @citizenId AND meeting_id = @meetingId");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@meetingId", meetingId);
            return ReadSingle(command, MapVote);
        }

        /// <summary>
        /// Menja preferirani datum glasa.
        /// </summary>
        public void Update(MeetingVote vote)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_meeting_vote
                SET preferred_date = @preferredDate
                WHERE citizen_id = @citizenId AND meeting_id = @meetingId");

            AddParameter(command, "@preferredDate", vote.PreferredDate);
            AddParameter(command, "@citizenId", vote.CitizenId);
            AddParameter(command, "@meetingId", vote.MeetingId);
            command.ExecuteNonQuery();
        }

        private MeetingVote MapVote(IDataReader reader)
        {
            var vote = new MeetingVote(
                Convert.ToInt64(reader["citizen_id"]),
                Convert.ToInt64(reader["meeting_id"]),
                Convert.ToDateTime(reader["preferred_date"])
            );
            typeof(MeetingVote).GetProperty("Id")!.SetValue(vote, Convert.ToInt64(reader["id"]));
            return vote;
        }
    }
}