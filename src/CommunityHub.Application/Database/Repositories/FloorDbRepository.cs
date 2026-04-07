using CommunityHub.Application.Domain;
using System;
using System.Data;

namespace CommunityHub.Application.Database.Repositories
{
    public class FloorDbRepository
    {
        public long Insert(Floor floor, long buildingId, IDbConnection connection, IDbTransaction transaction)
        {
            IDbCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO floor (building_id, floor_number)
                VALUES (@building_id, @floor_number)
                RETURNING id;";
            
            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@building_id";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@floor_number";
            floorNumberParam.Value = floor.Number;
            command.Parameters.Add(floorNumberParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }
    }
}