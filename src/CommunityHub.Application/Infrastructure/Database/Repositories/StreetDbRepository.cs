using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class StreetDbRepository : BaseDbRepository, IStreetRepository
    {
        public StreetDbRepository(IUnitOfWork uow) : base(uow) {}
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

            AddParameter(command, "@name", street.Name);
            AddParameter(command, "@start_number", street.StartNumber);
            AddParameter(command, "@end_number", street.EndNumber);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public Street? GetById(long id)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT name, start_number, end_number FROM street WHERE id = @streetId";
            AddParameter(command, "@streetId", id);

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