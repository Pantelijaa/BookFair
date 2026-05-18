using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class PriceDbRepository : BaseDbRepository, IPriceRepository
    {

        public PriceDbRepository(IDbSession dbSession) : base(dbSession) {}

        public void Insert(Price price, long serviceId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO servicer_service_price (service_id, amount, valid_from, valid_to)
                VALUES (@serviceId, @amount, @validFrom, @validTo)");

            AddParameter(command, "@serviceId", serviceId);
            AddParameter(command, "@amount", price.Amount);
            AddParameter(command, "@validFrom", price.ValidFrom.ToDateTime(TimeOnly.MinValue));
            AddParameter(command, "@validTo", price.ValidTo.ToDateTime(TimeOnly.MinValue));

            command.ExecuteNonQuery();
        }    

        public List<Price> GetByServiceId(long serviceId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, amount, valid_from, valid_to
                FROM servicer_service_price
                WHERE service_id = @serviceId
                ORDER BY valid_from DESC");

            AddParameter(command, "@serviceId", serviceId);
            
            return ReadList<Price>(command, MapReaderToEntity);
        }

        private Price MapReaderToEntity(IDataReader reader)
        {
            return new Price(
                reader.GetDecimal(1),
                DateOnly.FromDateTime(reader.GetDateTime(2)),
                DateOnly.FromDateTime(reader.GetDateTime(3)));
        }
    }
}
