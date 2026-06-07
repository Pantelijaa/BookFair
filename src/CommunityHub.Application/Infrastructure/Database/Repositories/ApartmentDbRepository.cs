using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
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

        public List<Apartment> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id, a.number, f.id, f.number
                FROM apartment a
                JOIN floor f ON a.floor_id = f.id
                WHERE f.building_id = @buildingId;");
            AddParameter(command, "@buildingId", buildingId);
            List<Apartment> apartments = new List<Apartment>();
            using (IDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    long apartmentId = reader.GetInt64(0);
                    int apartmentNumber = reader.GetInt32(1);
                    long floorId = reader.GetInt64(2);
                    int floorNumber = reader.GetInt32(3);
                    Apartment apt = new Apartment
                    (
                        apartmentId,
                        new Floor(floorId, floorNumber),
                        apartmentNumber
                    );
                    apartments.Add(apt);
                }
            }
            return apartments;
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
        // proverava da li postoji stan sa datim brojem u zgradi i vraca njegov id, ili null ako ne postoji
        public long? GetIdByBuildingAndNumber(long buildingId, int apartmentNumber)
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id
                FROM apartment a
                JOIN floor f ON a.floor_id = f.id
                WHERE f.building_id = @buildingId AND a.number = @apartmentNumber;");

            AddParameter(command, "@buildingId", buildingId);
            AddParameter(command, "@apartmentNumber", apartmentNumber);

            object? result = command.ExecuteScalar();
            if (result != null && result != DBNull.Value)
                return Convert.ToInt64(result);
            return null;
        }
    }
}

