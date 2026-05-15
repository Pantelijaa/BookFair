using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMeetingDbRepository : BaseDbRepository, IDistrictMeetingRepository
    {
        private const string MeetingSelectColumns = @"
            m.id, m.subject, m.hold_time, m.status, m.date_range_start, m.date_range_end, m.final_date, m.topic,
            d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
            u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
            c.id, c.name, c.country_id,
            co.id, co.name, co.label";

        private const string MeetingJoins = @"
            INNER JOIN district d ON m.district_id = d.id
            LEFT JOIN users u ON d.coordinator_id = u.id
            LEFT JOIN city c ON d.city_id = c.id
            LEFT JOIN country co ON c.country_id = co.id";

        public DistrictMeetingDbRepository(IDbSession dbSession) : base(dbSession) { }

        public List<DistrictMeeting> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand($@"
                SELECT {MeetingSelectColumns}
                FROM district_meeting m {MeetingJoins}
                WHERE d.id = @districtId
                ORDER BY m.date_range_start DESC");
            AddParameter(command, "@districtId", districtId);
            return ReadList<DistrictMeeting>(command, MapReaderToEntity);
        }

        public DistrictMeeting? GetById(long meetingId)
        {
            IDbCommand command = CreateCommand($@"
                SELECT {MeetingSelectColumns}
                FROM district_meeting m {MeetingJoins}
                WHERE m.id = @meetingId");
            AddParameter(command, "@meetingId", meetingId);
            return ReadSingle<DistrictMeeting?>(command, MapReaderToEntity);
        }

        public List<DistrictMeeting> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand($@"
                SELECT {MeetingSelectColumns}
                FROM district_meeting m {MeetingJoins}
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY m.date_range_start DESC");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<DistrictMeeting>(command, MapReaderToEntity);
        }

        public long Insert(DistrictMeeting meeting)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_meeting (district_id, topic, subject, hold_time, status, date_range_start, date_range_end, final_date)
                VALUES (@districtId, @topic, @subject, @holdTime, @status, @dateRangeStart, @dateRangeEnd, @scheduledDate)
                RETURNING id");
            AddMeetingParameters(command, meeting);
            object? result = command.ExecuteScalar();
            return result != null
                ? Convert.ToInt64(result)
                : throw new Exception("Failed to insert meeting");
        }

        public void Update(DistrictMeeting meeting)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_meeting
                SET topic = @topic,
                    subject = @subject,
                    hold_time = @holdTime,
                    status = @status,
                    date_range_start = @dateRangeStart,
                    date_range_end = @dateRangeEnd,
                    final_date = @scheduledDate
                WHERE id = @id");
            AddParameter(command, "@id", meeting.Id);
            AddMeetingParameters(command, meeting);
            int rows = command.ExecuteNonQuery();
            if (rows == 0)
                throw new Exception("Failed to update meeting - no rows affected");
        }

        private void AddMeetingParameters(IDbCommand command, DistrictMeeting meeting)
        {
            AddParameter(command, "@districtId", meeting.District.Id);
            AddParameter(command, "@topic", meeting.Topic);
            AddParameter(command, "@subject", meeting.Subject.ToString());
            AddParameter(command, "@holdTime", meeting.MeetingTime);
            AddParameter(command, "@status", meeting.Status.ToString());
            AddParameter(command, "@dateRangeStart", meeting.DateRangeStart);
            AddParameter(command, "@dateRangeEnd", meeting.DateRangeEnd);
            AddParameter(command, "@scheduledDate",
                meeting.ScheduledDate.HasValue ? (object)meeting.ScheduledDate.Value : DBNull.Value);
        }

        private DistrictMeeting MapReaderToEntity(IDataReader reader)
        {
            District district = MapDistrict(reader);
            return MapMeeting(reader, district);
        }

        private DistrictMeeting MapMeeting(IDataReader reader, District district)
        {
            long meetingId = reader.GetInt64(0);
            TimeOnly meetingTime = TimeOnly.FromTimeSpan((TimeSpan)reader.GetValue(2));
            DateOnly dateRangeStart = DateOnly.FromDateTime(reader.GetDateTime(4));
            DateOnly dateRangeEnd = DateOnly.FromDateTime(reader.GetDateTime(5));
            DateOnly? scheduledDate = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6));
            string topic = reader.GetString(7);

            Enum.TryParse(reader.GetString(1), true, out MeetingSubject subject);
            Enum.TryParse(reader.GetString(3), true, out MeetingStatus status);

            return new DistrictMeeting(district, topic, subject, meetingTime, dateRangeStart, dateRangeEnd)
            {
                Id = meetingId,
                Status = status,
                ScheduledDate = scheduledDate
            };
        }

        private District MapDistrict(IDataReader reader)
        {
            long districtId = reader.GetInt64(8);
            string name = reader.GetString(10);
            string description = reader.GetString(11);
            User? coordinator = MapCoordinator(reader);
            City? city = MapCity(reader);
            return new District(districtId, coordinator, name, description, null, city, new List<DistrictImage>());
        }

        private User? MapCoordinator(IDataReader reader)
        {
            if (reader.IsDBNull(14)) return null;
            Enum.TryParse(reader.GetString(20), true, out Role role);
            return new User(
                reader.GetInt64(14),
                reader.GetString(15),
                reader.GetString(16),
                reader.GetString(17),
                reader.GetString(18),
                reader.GetDateTime(19),
                role);
        }

        private City? MapCity(IDataReader reader)
        {
            if (reader.IsDBNull(21)) return null;
            var country = new Country(reader.GetInt64(24), reader.GetString(25), reader.GetString(26));
            return new City(reader.GetInt64(21), reader.GetString(22), country);
        }
    }
}