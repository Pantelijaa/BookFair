using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ApartmentDbRepository : BaseDbRepository, IApartmentRepository
    {
        public ApartmentDbRepository(IDbSession dbSession) : base(dbSession) {}

        public void Insert(Apartment apt, long floorId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO apartment (floor_id, number)
                VALUES (@floor_id, @number);");

            AddParameter(command, "@floor_id", floorId);
            AddParameter(command, "@number", apt.Number);

            command.ExecuteNonQuery();
        }

        public int? GetFloorNumber(long buildingId, int apartmentNumber)
        {
            IDbCommand command = CreateCommand(@"
                SELECT f.number
                FROM apartment a
                JOIN floor f ON a.floor_id = f.id
                WHERE f.building_id = @buildingId AND a.number = @apartmentNumber;");

            AddParameter(command, "@buildingId", buildingId);
            AddParameter(command, "@apartmentNumber", apartmentNumber);

            object? result = command.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return null;
        }
    }
}

