using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using NpgsqlTypes;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class SharedRoomBookingRequestDbRepository : BaseDbRepository, ISharedRoomBookingRequestRepository
    {

        public SharedRoomBookingRequestDbRepository(IDbSession dbSession) : base(dbSession) { }


        public List<SharedRoomBookingRequest> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
              SELECT srbr.id, srbr.booking_period, srbr.status, srbr.shared_room_id,
                    sr.rent_type AS rent_type, sr.name AS room_name, sr.description AS room_description,
                    srbr.resident_id, u.name AS resident_name, u.surname AS resident_surname
                FROM shared_room_booking_request srbr
                JOIN shared_room sr ON srbr.shared_room_id = sr.id
                JOIN users u ON srbr.resident_id = u.id
                WHERE sr.building_id = @buildingId;");
            AddParameter(command, "@buildingId", buildingId);

            return ReadList(command, mapReaderToSharedRoomBookingRequest);
        }

        public SharedRoomBookingRequest? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
              SELECT srbr.id, srbr.booking_period, srbr.status, srbr.shared_room_id,
                    sr.rent_type AS rent_type, sr.name AS room_name, sr.description AS room_description,
                    srbr.resident_id, u.name AS resident_name, u.surname AS resident_surname
                FROM shared_room_booking_request srbr
                JOIN shared_room sr ON srbr.shared_room_id = sr.id
                JOIN users u ON srbr.resident_id = u.id
                WHERE srbr.id = @id;");
            AddParameter(command, "@id", id);
            return ReadSingle(command, mapReaderToSharedRoomBookingRequest);
        }

        public long Update(SharedRoomBookingRequest sharedRoomBookingRequest)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE shared_room_booking_request
                SET booking_period = daterange(@startDate::date, @endDate::date, '[]'), status = @status::shared_room_booking_request_status , shared_room_id = @sharedRoomId, resident_id = @residentId
                WHERE id = @id;
            ");
            AddParameter(command, "@id", sharedRoomBookingRequest.Id);
            AddParameter(command, "@startDate", sharedRoomBookingRequest.StartDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@endDate", sharedRoomBookingRequest.EndDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@status", sharedRoomBookingRequest.Status.ToString());
            AddParameter(command, "@sharedRoomId", sharedRoomBookingRequest.SharedRoom.Id);
            AddParameter(command, "@residentId", sharedRoomBookingRequest.Resident.Id);
            command.ExecuteNonQuery();
            return sharedRoomBookingRequest.Id;
        }

        private SharedRoomBookingRequest mapReaderToSharedRoomBookingRequest(IDataReader reader)
        {
            var range = (NpgsqlRange<DateOnly>)reader["booking_period"];

            return new SharedRoomBookingRequest
            (
                id: Convert.ToInt64(reader["id"]),
                sharedRoom: new SharedRoom
                (
                    id: Convert.ToInt64(reader["shared_room_id"]),
                    name: reader["room_name"].ToString()!,
                    description: reader["room_description"].ToString()!,
                    rentType: Enum.Parse<SharedRoomRentType>(reader["rent_type"].ToString()!)
                ),
                resident: new User
                (
                    id: Convert.ToInt64(reader["resident_id"]),
                    name: reader["resident_name"].ToString()!,
                    surname: reader["resident_surname"].ToString()!
                ),
                startDate: range.LowerBound,
                endDate: range.UpperBoundIsInclusive ? range.UpperBound : range.UpperBound.AddDays(-1),
                status: Enum.Parse<SharedRoomBookingRequestStatus>(reader["status"].ToString()!)
            );
        }
    }
}
