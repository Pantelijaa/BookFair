using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingMembershipDbRepository : BaseDbRepository, IBuildingMembershipRepository
    {
        
        public BuildingMembershipDbRepository(IDbSession dbSession) : base(dbSession) {}
            
        // Upisuje novo clanstvo u bazu i vraca dodijeljeni ID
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
                SELECT building_membership.id, user_id, users.name as user_name, users.surname as user_surname,
                     building_id, floor_number, apartment_number, join_date 
                FROM building_membership
                JOIN users ON building_membership.user_id = users.id
                WHERE building_id = @buildingId");
            
            AddParameter(command, "@buildingId", buildingId);

            return ReadList(command, MapReaderToBuildingMembership);
        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*) FROM building_membership
                WHERE building_id = @buildingId AND apartment_number = @apartmentNumber");

            AddParameter(command, "@buildingId", buildingId);
            AddParameter(command, "@apartmentNumber", apartmentNumber);

            long count = Convert.ToInt64(command.ExecuteScalar());
            return count > 0;
        }

        public int CountByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
            SELECT COUNT(*) FROM building_membership 
            WHERE building_id = @buildingId");
            AddParameter(command, "@buildingId", buildingId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private BuildingMembership MapReaderToBuildingMembership(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long userId = reader.GetInt64(1);
            string userName = reader.GetString(2);
            string userSurname = reader.GetString(3);
            long bldngId = reader.GetInt64(4);
            int floorNumber = reader.GetInt32(5);
            int apartmentNumber = reader.GetInt32(6);
            DateOnly joinDate = DateOnly.FromDateTime(reader.GetDateTime(7));
            
            return new BuildingMembership(
                id: id,
                resident: new User(userId, userName, userSurname),
                building: new Building(bldngId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                floorNumber: floorNumber,
                apartmentNumber: apartmentNumber,
                joinDate: joinDate
            );
        }

        public List<BuildingMembership> GetAllByUserId(long userId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT bm.id, bm.user_id, u.name AS user_name, u.surname AS user_surname,
                       bm.building_id, bm.floor_number, bm.apartment_number, bm.join_date,
                       a.street, a.number AS street_number
                FROM building_membership bm
                JOIN users u ON u.id = bm.user_id
                JOIN building b ON b.id = bm.building_id
                JOIN address a ON a.id = b.address_id               
                WHERE bm.user_id = @userId;");
                
            AddParameter(command, "@userId", userId);
            return ReadList(command, MapReaderToBuildingMembership);
        }
    }
}
