using CommunityHub.Application.Domain;
using System.Data;

namespace CommunityHub.Application.Database.Repositories
{
    public class ApartmentDbRepository
    {
        public void Insert(Apartment apt, long floorId, IDbConnection connection, IDbTransaction transaction)
        {
            IDbCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO apartment (floor_id, number)
                VALUES (@floor_id, @number);";

            IDbDataParameter floorIdParam = command.CreateParameter();
            floorIdParam.ParameterName = "@floor_id";
            floorIdParam.Value = floorId;
            command.Parameters.Add(floorIdParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@number";
            apartmentNumberParam.Value = apt.Number;
            command.Parameters.Add(apartmentNumberParam);

            command.ExecuteNonQuery();
        }
    }
}