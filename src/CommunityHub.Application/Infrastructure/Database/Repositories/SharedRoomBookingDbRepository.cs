using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using CommunityHub.Application.Core.Domain;
using NpgsqlTypes;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class SharedRoomBookingDbRepository : BaseDbRepository, ISharedRoomBookingRepository
    {
        public SharedRoomBookingDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(SharedRoomBooking booking)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO shared_room_booking (shared_room_id, booking_period)
                VALUES (@roomId, @bookingPeriod);
                SELECT CAST(SCOPE_IDENTITY() as bigint);");
            var range = new NpgsqlRange<DateOnly>(booking.StartDate, booking.EndDate);
            AddParameter(command, "@roomId", booking.SharedRoom.Id);
            AddParameter(command, "@bookingPeriod", range);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public bool IsRoomAvailableInWholeRange(long id, DateOnly startDate, DateOnly endDate)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) 
                FROM shared_room_booking 
                WHERE shared_room_id = @roomId 
                AND booking_period && daterange(@startDate::date, @endDate::date, '[]');");

            AddParameter(command, "@roomId", id);
            AddParameter(command, "@startDate", startDate);
            AddParameter(command, "@endDate", endDate);

            long overlappingBookingsCount = Convert.ToInt64(command.ExecuteScalar());
            return overlappingBookingsCount == 0;
        }

        public List<(DateOnly StartDate, DateOnly EndDate)> FindNextAvailableDates(long roomId, DateOnly originalStart, DateOnly originalEnd)
        {
            int count = 2;
            int duration = originalEnd.DayNumber - originalStart.DayNumber;

            return Enumerable
                .Range(1, count * 365)
                .Select(offset => originalEnd.AddDays(offset))
                .Select(start => (StartDate: start, EndDate: start.AddDays(duration)))
                .Where(range => IsRoomAvailableInWholeRange(roomId, range.StartDate, range.EndDate))
                .Take(count)
                .ToList();
        }

        public List<string> GetFreeDaysInRange(long id, DateOnly startDate, DateOnly endDate)
        {
            IDbCommand command = CreateCommand(@"
                WITH target_range AS (
                    SELECT generate_series(
                        @startDate::date, 
                        @endDate::date, 
                        '1 day'::interval
                    )::date AS free_date
                )
                SELECT free_date
                FROM target_range
                EXCEPT
                SELECT generate_series(lower(booking_period), upper(booking_period), '1 day')
                FROM shared_room_booking
                WHERE shared_room_id = @id
                ORDER BY free_date;
            ");
            AddParameter(command, "@id", id);
            AddParameter(command, "@startDate", startDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@endDate", endDate.ToString("yyyy-MM-dd"));
            List<string> freeDays = new List<string>();
            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                freeDays.Add(DateOnly.FromDateTime(reader.GetDateTime(0)).ToString("yyyy-MM-dd"));
            }
            return freeDays;
        }
    }
}