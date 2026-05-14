using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class MeetingDbRepository : BaseDbRepository, IMeetingRepository
    {
        public MeetingDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Vraća sve sastanke datog kvarta.
        /// </summary>
        public List<Meeting> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, district_id, topic, hold_time, date_range_start, date_range_end, final_date, status
                FROM district_meeting
                WHERE district_id = @districtId
                ORDER BY date_range_start");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapMeeting);
        }

        /// <summary>
        /// Vraća sastanak po ID-u.
        /// </summary>
        public Meeting? GetById(long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, district_id, topic, hold_time, date_range_start, date_range_end, final_date, status
                FROM district_meeting
                WHERE id = @meetingId");

            AddParameter(command, "@meetingId", meetingId);
            return ReadSingle(command, MapMeeting);
        }

        private Meeting MapMeeting(IDataReader reader)
        {
            var meeting = new Meeting(
                Convert.ToInt64(reader["district_id"]),
                reader["topic"].ToString()!,
                (TimeSpan)reader["hold_time"],
                Convert.ToDateTime(reader["date_range_start"]),
                Convert.ToDateTime(reader["date_range_end"])
            );

            typeof(Meeting).GetProperty("Id")!.SetValue(meeting, Convert.ToInt64(reader["id"]));

            if (reader["final_date"] != DBNull.Value)
                meeting.Schedule(Convert.ToDateTime(reader["final_date"]));

            return meeting;
        }
    }
}