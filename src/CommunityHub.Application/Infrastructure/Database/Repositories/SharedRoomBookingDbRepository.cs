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
                VALUES (@roomId, @residentId, @bookingPeriod);
                SELECT CAST(SCOPE_IDENTITY() as bigint);");
            var range = new NpgsqlRange<DateOnly>(booking.StartDate, booking.EndDate);
            AddParameter(command, "@roomId", booking.SharedRoom.Id);
            AddParameter(command, "@bookingPeriod", range);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public bool IsRoomAvailable(long roomId, DateOnly startDate, DateOnly endDate)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) 
                FROM shared_room_booking 
                WHERE shared_room_id = @roomId 
                AND booking_period && daterange(@startDate::date, @endDate::date, '[]');");

            AddParameter(command, "@roomId", roomId);
            AddParameter(command, "@startDate", startDate);
            AddParameter(command, "@endDate", endDate);

            long overlappingBookingsCount = Convert.ToInt64(command.ExecuteScalar());
            return overlappingBookingsCount == 0;
        }
    }
}