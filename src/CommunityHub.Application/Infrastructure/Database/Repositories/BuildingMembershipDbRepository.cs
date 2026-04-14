using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingMembershipDbRepository : IBuildingMembershipRepository
    {
        private readonly IUnitOfWork _uow;

        public BuildingMembershipDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }
            
        // Upisuje novo clanstvo u bazu i vraca dodijeljeni ID
        public long Insert(BuildingMembership membership)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                INSERT INTO building_membership 
                    (user_id, building_id, floor_number, apartment_number, join_date)
                VALUES 
                    (@userId, @buildingId, @floorNumber, @apartmentNumber, @joinDate)
                RETURNING id;";

            IDbDataParameter userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = membership.Resident.Id;
            command.Parameters.Add(userIdParam);

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = membership.Building.Id;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@floorNumber";
            floorNumberParam.Value = membership.FloorNumber;
            command.Parameters.Add(floorNumberParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@apartmentNumber";
            apartmentNumberParam.Value = membership.ApartmentNumber;
            command.Parameters.Add(apartmentNumberParam);

            IDbDataParameter joinDateParam = command.CreateParameter();
            joinDateParam.ParameterName = "@joinDate";
            joinDateParam.Value = membership.JoinDate.ToDateTime(TimeOnly.MinValue);
            command.Parameters.Add(joinDateParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<BuildingMembership> GetAllByBuildingId(long buildingId)
        {
            List<BuildingMembership> memberships = new List<BuildingMembership>();
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;
            command.CommandText = @"
                SELECT id, user_id, users.name as user_name, users.surname as user_surname,
                     building_id, floor_number, apartment_number, join_date 
                FROM building_membership
                JOIN users ON building_membership.user_id = users.id
                WHERE building_id = @buildingId";
            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);
            using (IDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    long id = reader.GetInt64(0);
                    long userId = reader.GetInt64(1);
                    string userName = reader.GetString(2);
                    string userSurname = reader.GetString(3);
                    long bldngId = reader.GetInt64(4);
                    int floorNumber = reader.GetInt32(5);
                    int apartmentNumber = reader.GetInt32(6);
                    DateOnly joinDate = DateOnly.FromDateTime(reader.GetDateTime(7));
                    memberships.Add(new BuildingMembership(
                        id: id,
                        resident: new User(userId, userName, userSurname),
                        building: new Building(bldngId, null!, null!, null!, null!, 0, new List<Floor>(), new List<BuildingImage>()),
                        floorNumber: floorNumber,
                        apartmentNumber: apartmentNumber,
                        joinDate: joinDate
                    ));
                }
            }
            return memberships;
        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                SELECT COUNT(*) FROM building_membership
                WHERE building_id = @buildingId AND apartment_number = @apartmentNumber";

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter aptParam = command.CreateParameter();
            aptParam.ParameterName = "@apartmentNumber";
            aptParam.Value = apartmentNumber;
            command.Parameters.Add(aptParam);

            long count = Convert.ToInt64(command.ExecuteScalar());
            return count > 0;
        }
    }
}
