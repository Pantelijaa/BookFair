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
              SELECT srbr.id, srbr.booking_period, srbr.original_booking_period, srbr.status, srbr.shared_room_id,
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
              SELECT srbr.id, srbr.booking_period, srbr.original_booking_period, srbr.status, srbr.shared_room_id,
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

            DateOnly? origStart = null;
            DateOnly? origEnd = null;
            if (reader["original_booking_period"] != DBNull.Value)
            {
                var origRange = (NpgsqlRange<DateOnly>)reader["original_booking_period"];
                origStart = origRange.LowerBound;
                origEnd = origRange.UpperBoundIsInclusive
                    ? origRange.UpperBound
                    : origRange.UpperBound.AddDays(-1);
            }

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
                status: Enum.Parse<SharedRoomBookingRequestStatus>(reader["status"].ToString()!),
                originalStartDate: origStart,
                originalEndDate: origEnd
            );
        }

        //Nakon unosa opsega datuma, kreira se zahtjev za iznajmljivanje koji ima status 'na čekanju'
        public long Insert(SharedRoomBookingRequest request)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO shared_room_booking_request
                    (shared_room_id, resident_id, booking_period, status)
                VALUES
                    (@sharedRoomId, @residentId,
                     daterange(@startDate::date, @endDate::date, '[]'),
                     @status::shared_room_booking_request_status)
                RETURNING id;");

            AddParameter(command, "@sharedRoomId", request.SharedRoom.Id);
            AddParameter(command, "@residentId", request.Resident.Id);
            AddParameter(command, "@startDate", request.StartDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@endDate", request.EndDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@status", request.Status.ToString());

            object? result = command.ExecuteScalar();
            if (result != null)
                return Convert.ToInt64(result);

            throw new Exception("Failed to insert SharedRoomBookingRequest");
        }

        public List<SharedRoomBookingRequest> GetAllByResidentId(long residentId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT srbr.id, srbr.booking_period, srbr.original_booking_period, srbr.status, srbr.shared_room_id,
                       sr.rent_type AS rent_type, sr.name AS room_name,
                       sr.description AS room_description,
                       srbr.resident_id, u.name AS resident_name, u.surname AS resident_surname
                FROM shared_room_booking_request srbr
                JOIN shared_room sr ON srbr.shared_room_id = sr.id
                JOIN users u ON srbr.resident_id = u.id
                WHERE srbr.resident_id = @residentId
                ORDER BY lower(srbr.booking_period) DESC;");

            AddParameter(command, "@residentId", residentId);
            return ReadList(command, mapReaderToSharedRoomBookingRequest);
        }
        public void Delete(long requestId)
        {
            IDbCommand command = CreateCommand(@"
                DELETE FROM shared_room_booking_request
                WHERE id = @id;");

            AddParameter(command, "@id", requestId);
            command.ExecuteNonQuery();
        }

    }

}