using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using NpgsqlTypes;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class SharedRoomDbRepository : BaseDbRepository, ISharedRoomRepository
    {
        public SharedRoomDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(SharedRoom sharedRoom)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO shared_room (name, description, floor_id, building_id, rent_type)
                VALUES (@name, @description, @floor_id, @building_id, @rent_type::rent_type)
                RETURNING id;");
            AddParameter(command, "@name", sharedRoom.Name);
            AddParameter(command, "@description", sharedRoom.Description);
            AddParameter(command, "@floor_id", sharedRoom.Floor.Id);
            AddParameter(command, "@building_id", sharedRoom.Building.Id);
            AddParameter(command, "@rent_type", sharedRoom.RentType.ToString());
            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt64(result);
            }
            throw new Exception("Failed to insert Shared Room");
        }

        public List<SharedRoom> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sr.id, sr.name, sr.description, sr.floor_id, sr.building_id, sr.rent_type,
                    srb.id AS booking_id, srb.booking_period,
                    f.id AS floor_id, f.number AS floor_number
                FROM shared_room AS sr
                LEFT JOIN shared_room_booking AS srb ON sr.id = srb.shared_room_id
                LEFT JOIN floor AS f ON sr.floor_id = f.id
                WHERE sr.building_id = @buildingId
                ORDER BY f.number;");
            AddParameter(command, "@buildingId", buildingId);
            return ReadListGrouped(
                command,
                MapReaderToSharedRoom,
                MapReaderToBooking,
                (room, bookings) => bookings.ForEach(room.AddBooking)
            );
        }

        public SharedRoom? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT sr.id, sr.name, sr.description, sr.floor_id, sr.building_id, sr.rent_type,
                    srb.id AS booking_id, srb.booking_period,
                    f.id AS floor_id, f.number AS floor_number
                FROM shared_room AS sr
                LEFT JOIN shared_room_booking AS srb ON sr.id = srb.shared_room_id
                LEFT JOIN floor AS f ON sr.floor_id = f.id
                WHERE sr.id = @id
                ORDER BY f.number;");
            AddParameter(command, "@id", id);
            return ReadSingleGrouped(
                command,
                MapReaderToSharedRoom, 
                MapReaderToBooking, 
                (room, bookings) => bookings.ForEach(room.AddBooking));
        }

        private SharedRoom MapReaderToSharedRoom(IDataReader reader)
        {
            return new SharedRoom(
                id: Convert.ToInt64(reader["id"]),
                name: reader["name"].ToString()!,
                description: reader["description"].ToString()!,
                floor: new Floor(
                    id: Convert.ToInt64(reader["floor_id"]),
                    number: Convert.ToInt32(reader["floor_number"])
                ),
                building: null!,
                rentType: Enum.Parse<SharedRoomRentType>(reader["rent_type"].ToString()!),
                bookings: new List<SharedRoomBooking>()
            );
        }

        private SharedRoomBooking? MapReaderToBooking(IDataReader reader, SharedRoom sharedRoom)
        {
            if (reader["booking_id"] == DBNull.Value)
                return null;

            var range = (NpgsqlRange<DateOnly>)reader["booking_period"];

            return new SharedRoomBooking(
                sharedRoom: sharedRoom,
                startDate: range.LowerBound,
                endDate: range.UpperBoundIsInclusive ? range.UpperBound : range.UpperBound.AddDays(-1)
            );
        }
    }
}
