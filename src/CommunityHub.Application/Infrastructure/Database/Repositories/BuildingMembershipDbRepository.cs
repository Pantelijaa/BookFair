using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingMembershipDbRepository : BaseDbRepository, IBuildingMembershipRepository
    {
        public BuildingMembershipDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(BuildingMembership membership)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO building_membership
                    (user_id, building_id, floor_number, apartment_number, join_date)
                VALUES
                    (@userId, @buildingId, @floorNumber, @apartmentNumber, @joinDate)
                RETURNING id;");

            AddParameter(command, "@userId", membership.Resident.Id);
            AddParameter(command, "@buildingId", membership.Building.Id);
            AddParameter(command, "@floorNumber", membership.FloorNumber);
            AddParameter(command, "@apartmentNumber", membership.ApartmentNumber);
            AddParameter(command, "@joinDate", membership.JoinDate.ToDateTime(TimeOnly.MinValue));

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<BuildingMembership> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT bm.id, bm.user_id,
                       u.name AS user_name, u.surname AS user_surname,
                       bm.building_id, bm.floor_number, bm.apartment_number, bm.join_date
                FROM   building_membership bm
                JOIN   users u ON u.id = bm.user_id
                WHERE  bm.building_id = @buildingId;");

            AddParameter(command, "@buildingId", buildingId);
            return ReadList(command, MapReaderToBuildingMembership);
        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) FROM building_membership
                WHERE building_id = @buildingId AND apartment_number = @apartmentNumber;");

            AddParameter(command, "@buildingId", buildingId);
            AddParameter(command, "@apartmentNumber", apartmentNumber);
            return Convert.ToInt64(command.ExecuteScalar()) > 0;
        }

        public int CountByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) FROM building_membership
                WHERE building_id = @buildingId;");

            AddParameter(command, "@buildingId", buildingId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<BuildingMembership> GetAllByUserId(long userId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT bm.id, bm.user_id,
                       u.name AS user_name, u.surname AS user_surname,
                       bm.building_id, bm.floor_number, bm.apartment_number, bm.join_date,
                       a.street, a.number AS street_number
                FROM   building_membership bm
                JOIN   users    u ON u.id    = bm.user_id
                JOIN   building b ON b.id    = bm.building_id
                JOIN   address  a ON a.id    = b.address_id
                WHERE  bm.user_id = @userId;");

            AddParameter(command, "@userId", userId);
            return ReadList(command, MapReaderToBuildingMembershipWithAddress);
        }

        //Mapper za upite koji NE dohvataju adresu ,GetAllByBuildingId
        private BuildingMembership MapReaderToBuildingMembership(IDataReader reader)
        {
            return new BuildingMembership(
                id: Convert.ToInt64(reader["id"]),
                resident: new User(Convert.ToInt64(reader["user_id"]),
                                          reader["user_name"].ToString()!,
                                          reader["user_surname"].ToString()!),
                building: new Building(Convert.ToInt64(reader["building_id"]),
                                              null!, null!, null!, null!, 0,
                                              new List<Floor>(), new List<BuildingImage>()),
                floorNumber: Convert.ToInt32(reader["floor_number"]),
                apartmentNumber: Convert.ToInt32(reader["apartment_number"]),
                joinDate: DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("join_date")))
            );
        }

        // Mapper za upite koji dohvataju i adresu (GetAllByUserId).
      
        private BuildingMembership MapReaderToBuildingMembershipWithAddress(IDataReader reader)
        {
            var address = new Address(
                street: reader["street"].ToString()!,
                number: Convert.ToInt32(reader["street_number"])
            );

            var building = new Building(
                id: Convert.ToInt64(reader["building_id"]),
                manager: null!,
                address: address,
                neighborhood: null!,
                city: null!,
                numberOfFloors: 0,
                floors: new List<Floor>(),
                pathToImages: new List<BuildingImage>()
            );

            object joinDateRaw = reader["join_date"];
            DateOnly joinDate = joinDateRaw is DateOnly jd ? jd : DateOnly.FromDateTime(Convert.ToDateTime(joinDateRaw));

            return new BuildingMembership(
                id: Convert.ToInt64(reader["id"]),
                resident: new User(Convert.ToInt64(reader["user_id"]),
                                          reader["user_name"].ToString()!,
                                          reader["user_surname"].ToString()!),
                building: building,
                floorNumber: Convert.ToInt32(reader["floor_number"]),
                apartmentNumber: Convert.ToInt32(reader["apartment_number"]),
                joinDate: joinDate
            );
        }
    } //..raz?
}