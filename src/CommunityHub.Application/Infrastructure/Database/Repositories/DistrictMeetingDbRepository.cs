using System;
using System.Data;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Session;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    internal class DistrictMeetingDbRepository : BaseDbRepository , IDistrictMeetingRepository
    {
        public DistrictMeetingDbRepository(IDbSession dbSession) : base(dbSession) { }

        /// <summary>
        /// Gets all meetings for a specific district
        /// </summary>
        public List<DistrictMeeting> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT m.id, m.subject, m.meeting_time, m.status, m.date_range_start, m.date_range_end, m.scheduled_date,
                       d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.id, co.name, co.label
                FROM meeting m
                INNER JOIN district d ON m.district_id = d.id
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE d.id = @districtId
                ORDER BY m.date_range_start DESC");
            AddParameter(command, "@districtId", districtId);
            return ReadList<DistrictMeeting>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Gets a specific meeting by ID
        /// </summary>
        public DistrictMeeting? GetById(long meetingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT m.id, m.subject, m.meeting_time, m.status, m.date_range_start, m.date_range_end, m.scheduled_date,
                       d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.id, co.name, co.label
                FROM meeting m
                INNER JOIN district d ON m.district_id = d.id
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE m.id = @meetingId");
            AddParameter(command, "@meetingId", meetingId);
            return ReadSingle<DistrictMeeting?>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Gets all meetings for a specific coordinator across all their districts
        /// </summary>
        public List<DistrictMeeting> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT m.id, m.subject, m.meeting_time, m.status, m.date_range_start, m.date_range_end, m.scheduled_date,
                       d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.id, co.name, co.label
                FROM meeting m
                INNER JOIN district d ON m.district_id = d.id
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY m.date_range_start DESC");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<DistrictMeeting>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Inserts a new meeting and returns its ID
        /// </summary>
        public long Insert(DistrictMeeting meeting)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO meeting (district_id, subject, meeting_time, status, date_range_start, date_range_end, scheduled_date)
                VALUES (@districtId, @subject, @meetingTime, @status, @dateRangeStart, @dateRangeEnd, @scheduledDate)
                RETURNING id");
            AddParameter(command, "@districtId", meeting.District.Id);
            AddParameter(command, "@subject", meeting.Subject.ToString());
            AddParameter(command, "@meetingTime", meeting.MeetingTime);
            AddParameter(command, "@status", meeting.Status.ToString());
            AddParameter(command, "@dateRangeStart", meeting.DateRangeStart);
            AddParameter(command, "@dateRangeEnd", meeting.DateRangeEnd);
            AddParameter(command, "@scheduledDate", meeting.ScheduledDate.HasValue ? (object)meeting.ScheduledDate.Value : DBNull.Value);

            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt64(result);
            }
            throw new Exception("Failed to insert meeting");
        }

        /// <summary>
        /// Updates an existing meeting
        /// </summary>
        public void Update(DistrictMeeting meeting)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE meeting
                SET subject = @subject,
                    meeting_time = @meetingTime,
                    status = @status,
                    date_range_start = @dateRangeStart,
                    date_range_end = @dateRangeEnd,
                    scheduled_date = @scheduledDate
                WHERE id = @id");
            AddParameter(command, "@id", meeting.Id);
            AddParameter(command, "@subject", meeting.Subject.ToString());
            AddParameter(command, "@meetingTime", meeting.MeetingTime);
            AddParameter(command, "@status", meeting.Status.ToString());
            AddParameter(command, "@dateRangeStart", meeting.DateRangeStart);
            AddParameter(command, "@dateRangeEnd", meeting.DateRangeEnd);
            AddParameter(command, "@scheduledDate", meeting.ScheduledDate.HasValue ? (object)meeting.ScheduledDate.Value : DBNull.Value);

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected == 0)
            {
                throw new Exception("Failed to update meeting - no rows affected");
            }
        }

        /// <summary>
        /// Maps a database reader row to a DistrictMeeting object
        /// </summary>
        private DistrictMeeting MapReaderToEntity(IDataReader reader)
        {
            var district = MapReaderToDistrict(reader);
            var meeting = MapReaderToMeeting(reader, district);
            return meeting;
        }

        private DistrictMeeting MapReaderToMeeting(IDataReader reader, District district)
        {
            long meetingId = reader.GetInt64(0);
            string subjectStr = reader.GetString(1);
            TimeOnly meetingTime = TimeOnly.FromTimeSpan((TimeSpan)reader.GetValue(2));
            string statusStr = reader.GetString(3);
            DateOnly dateRangeStart = DateOnly.FromDateTime(reader.GetDateTime(4));
            DateOnly dateRangeEnd = DateOnly.FromDateTime(reader.GetDateTime(5));
            DateOnly? scheduledDate = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6));

            Enum.TryParse(subjectStr, true, out MeetingSubject subject);
            Enum.TryParse(statusStr, true, out MeetingStatus status);

            var meeting = new DistrictMeeting(district, subject, meetingTime, dateRangeStart, dateRangeEnd)
            {
                Id = meetingId,
                Status = status,
                ScheduledDate = scheduledDate
            };

            return meeting;
        }

        private District MapReaderToDistrict(IDataReader reader)
        {
            long districtId = reader.GetInt64(7);
            string districtName = reader.GetString(9);
            string districtDescription = reader.GetString(10);
            decimal budget = reader.GetDecimal(12);

            User? coordinator = MapReaderToCoordinator(reader);
            City? city = MapReaderToCity(reader);

            var district = new District(districtId, coordinator, districtName, districtDescription, null, city, new List<DistrictImage>());
            return district;
        }

        private User? MapReaderToCoordinator(IDataReader reader)
        {
            if (reader.IsDBNull(13))
                return null;

            long userId = reader.GetInt64(13);
            string username = reader.GetString(14);
            string password = reader.GetString(15);
            string userFullName = reader.GetString(16);
            string surname = reader.GetString(17);
            DateTime birthday = reader.GetDateTime(18);
            Enum.TryParse(reader.GetString(19), true, out Role role);

            return new User(userId, username, password, userFullName, surname, birthday, role);
        }

        private City? MapReaderToCity(IDataReader reader)
        {
            if (reader.IsDBNull(20))
                return null;

            long cityIdFromDb = reader.GetInt64(20);
            string cityName = reader.GetString(21);
            long countryId = reader.GetInt64(23);
            string countryName = reader.GetString(24);
            string countryLabel = reader.GetString(25);

            var country = new Country(countryId, countryName, countryLabel);
            return new City(cityIdFromDb, cityName, country);
        }
    }
}
