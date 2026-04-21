using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingMembershipDbRepository : BaseDbRepository, IBuildingMembershipRepository
    {
        
        public BuildingMembershipDbRepository(IUnitOfWork uow) : base(uow) {}
            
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
    }
}
