using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class StreetDbRepository : IStreetRepository
    {
        private readonly IUnitOfWork _uow;
        public StreetDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public long Insert(Street street)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if(_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO street (name, start_number, end_number)
                VALUES (@name, @start_number, @end_number)
                RETURNING id;";

            IDbDataParameter nameParam = command.CreateParameter();
            nameParam.ParameterName = "@name";
            nameParam.Value = street.Name;
            command.Parameters.Add(nameParam);

            IDbDataParameter startNumberParam = command.CreateParameter();
            startNumberParam.ParameterName = "@start_number";
            startNumberParam.Value = street.StartNumber;
            command.Parameters.Add(startNumberParam);

            IDbDataParameter endNumberParam = command.CreateParameter();
            endNumberParam.ParameterName = "@end_number";
            endNumberParam.Value = street.EndNumber;
            command.Parameters.Add(endNumberParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public Street? GetById(long id)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT name, start_number, end_number FROM street WHERE id = @streetId";
            IDbDataParameter streetIdParam = command.CreateParameter();
            streetIdParam.ParameterName = "@streetId";
            streetIdParam.Value = id;
            command.Parameters.Add(streetIdParam);

            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                string name = reader.GetString(0);
                int startNumber = reader.GetInt32(1);
                int endNumber = reader.GetInt32(2);
                return new Street(id, name, startNumber, endNumber);
            }
            return null;
        }
    }
}

