using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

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
    }
}
