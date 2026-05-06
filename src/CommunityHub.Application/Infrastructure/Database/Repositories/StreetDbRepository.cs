using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class StreetDbRepository : BaseDbRepository, IStreetRepository
    {
        public StreetDbRepository(IDbSession dbSession) : base(dbSession) {}
        
        public long Insert(Street street)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO street (name, start_number, end_number)
                VALUES (@name, @start_number, @end_number)
                RETURNING id;");

            AddParameter(command, "@name", street.Name);
            AddParameter(command, "@start_number", street.StartNumber);
            AddParameter(command, "@end_number", street.EndNumber);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public Street? GetById(long id)
        {
            IDbCommand command = CreateCommand("SELECT name, start_number, end_number FROM street WHERE id = @streetId");
            AddParameter(command, "@streetId", id);

            return ReadSingle(command, reader => MapReaderToEntity(id, reader));
        }

        private Street MapReaderToEntity(long id, IDataReader reader)
        {
            return new Street(
                id,
                reader.GetString(0),
                reader.GetInt32(1),
                reader.GetInt32(2)
            );
        }
    }
}