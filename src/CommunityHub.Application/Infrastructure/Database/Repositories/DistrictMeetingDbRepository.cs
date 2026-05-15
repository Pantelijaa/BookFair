using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMeetingDbRepository : BaseDbRepository, IDistrictMeetingRepository
    {
        private const string MeetingSelectColumns = @"
            m.id, m.subject, m.hold_time, m.status, m.date_range_start, m.date_range_end, m.final_date,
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
                INSERT INTO district_meeting 
                  (district_id, subject, hold_time, status, date_range_start, date_range_end, final_date)
                VALUES 
                  (@districtId, @subject::meeting_subject, @holdTime, @status::meeting_status, @dateRangeStart, @dateRangeEnd, @scheduledDate)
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
                SET subject = @subject::meeting_subject,
                    hold_time = @holdTime,
                    status = @status::meeting_status,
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
            AddParameter(command, "@subject", meeting.Subject.ToString());
            // Npgsql 10 expects TimeOnly for TIME columns and DateOnly for DATE columns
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

            // Npgsql 10: TIME column → TimeOnly (not TimeSpan)
            TimeOnly meetingTime = reader.GetValue(2) is TimeOnly to
                ? to
                : TimeOnly.FromTimeSpan((TimeSpan)reader.GetValue(2));

            // Npgsql 10: DATE column → DateOnly (not DateTime)
            DateOnly dateRangeStart = reader.GetValue(4) is DateOnly ds
                ? ds
                : DateOnly.FromDateTime(reader.GetDateTime(4));
            DateOnly dateRangeEnd = reader.GetValue(5) is DateOnly de
                ? de
                : DateOnly.FromDateTime(reader.GetDateTime(5));
            DateOnly? scheduledDate = reader.IsDBNull(6)
                ? null
                : reader.GetValue(6) is DateOnly sd
                    ? sd
                    : DateOnly.FromDateTime(reader.GetDateTime(6));

            Enum.TryParse(reader.GetString(1), true, out MeetingSubject subject);
            Enum.TryParse(reader.GetString(3), true, out MeetingStatus status);

            return new DistrictMeeting(district, subject, meetingTime, dateRangeStart, dateRangeEnd)
            {
                Id = meetingId,
                Status = status,
                ScheduledDate = scheduledDate
            };
        }

        private District MapDistrict(IDataReader reader)
        {
            // Column order: 0=m.id,1=m.subject,2=m.hold_time,3=m.status,4=m.date_range_start,
            //   5=m.date_range_end,6=m.final_date, 7=d.id,8=d.coordinator_id,9=d.name,
            //   10=d.description,11=d.city_id,12=d.budget, 13=u.id,14=u.username,15=u.password,
            //   16=u.name,17=u.surname,18=u.birthday,19=u.role, 20=c.id,21=c.name,22=c.country_id,
            //   23=co.id,24=co.name,25=co.label
            long districtId = reader.GetInt64(7);
            string name = reader.GetString(9);
            string description = reader.GetString(10);
            User? coordinator = MapCoordinator(reader);
            City? city = MapCity(reader);
            return new District(districtId, coordinator, name, description, null, city, new List<DistrictImage>());
        }

        private User? MapCoordinator(IDataReader reader)
        {
            if (reader.IsDBNull(13)) return null;
            Enum.TryParse(reader.GetString(19), true, out Role role);
            // Npgsql 10: birthday DATE column returns DateOnly
            var bdRaw = reader.GetValue(18);
            DateTime birthday = bdRaw is DateOnly bd ? bd.ToDateTime(TimeOnly.MinValue) : Convert.ToDateTime(bdRaw);
            return new User(
                reader.GetInt64(13),
                reader.GetString(14),
                reader.GetString(15),
                reader.GetString(16),
                reader.GetString(17),
                birthday,
                role);
        }

        private City? MapCity(IDataReader reader)
        {
            if (reader.IsDBNull(20)) return null;
            var country = new Country(reader.GetInt64(23), reader.GetString(24), reader.GetString(25));
            return new City(reader.GetInt64(20), reader.GetString(21), country);
        }
    }
}